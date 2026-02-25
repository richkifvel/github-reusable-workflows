import os
import semver
from datadog_api_client import ApiClient, Configuration
from datadog_api_client.v1.api.authentication_api import AuthenticationApi
from datadog_api_client.v2.api.logs_api import LogsApi
from datadog_api_client.v2.model.logs_aggregate_request import LogsAggregateRequest
from datadog_api_client.v2.model.logs_aggregation_function import LogsAggregationFunction
from datadog_api_client.v2.model.logs_compute import LogsCompute
from datadog_api_client.v2.model.logs_compute_type import LogsComputeType
from datadog_api_client.v2.model.logs_query_filter import LogsQueryFilter
from datadog_api_client.v2.model.logs_group_by import LogsGroupBy
from datadog_api_client.v2.model.logs_aggregate_sort import LogsAggregateSort
from datadog_api_client.v2.model.logs_sort_order import LogsSortOrder
from datadog_api_client.v2.model.logs_aggregate_sort_type import LogsAggregateSortType

configuration = Configuration()

def run_datadog_rapptr_version_log_search():
  body = LogsAggregateRequest(
    compute=[
        LogsCompute(
            aggregation=LogsAggregationFunction.COUNT,
            type=LogsComputeType.TOTAL,
            metric="count"
        ),
    ],
    filter=LogsQueryFilter(
        _from="now-3d",   # 3 days so it always has at least 1 day to work with. The weekend edge case
        indexes=[
            "main",
        ],
        query="service:(RapptrWeb OR RapptrEngine) -container_name:* @environment:(prod) -@Tenant:demo-aa",
        to="now",
    ),
    group_by=[
      LogsGroupBy(
        facet="@tenant",
        limit=1000,
        sort=LogsAggregateSort(
          metric="count",
          aggregation=LogsAggregationFunction.COUNT,
          order=LogsSortOrder.DESCENDING,
          type=LogsAggregateSortType.MEASURE
        )
      ),
      LogsGroupBy(
        facet="@version",
        limit=5,
        sort=LogsAggregateSort(
          metric="count",
          aggregation=LogsAggregationFunction.COUNT,
          order=LogsSortOrder.DESCENDING,
          type=LogsAggregateSortType.MEASURE
        )
      )
    ]
  )
  
  with ApiClient(configuration) as api_client:
    api_instance = LogsApi(api_client)
    response = api_instance.aggregate_logs(body=body)

  return response

def get_rapptr_version_from_datadog():
  response = run_datadog_rapptr_version_log_search()
  print("Response from Datadog:\n", response)

  # Collect all versions by client 
  versions_by_tenant = {}
  try:
    for group in response["data"]["buckets"]:
      dotnet_formatted_version = group["by"]["@version"]    # a.b.ccccc.d
      truncated_version = dotnet_formatted_version[:-2]     # a.b.ccccc
      truncated_out_suffix = dotnet_formatted_version[-2:]   # .d

      # ensure we're is still NOT using the .d component (should be 0)
      assert truncated_out_suffix == '.0'

      version = semver.Version.parse(truncated_version)
      tenant = group["by"]["@tenant"]  

      if tenant in versions_by_tenant:
        versions_by_tenant[tenant]["versions"].append(version)
      else:
        new_versions_list = []
        new_versions_list.append(version)
        inner_dict = {}
        inner_dict["versions"] = new_versions_list
        inner_dict["highest"] = None
        versions_by_tenant[tenant] = inner_dict
  except Exception as e:
    raise Exception("Failed to parse response of Datadog query with error:", e)

  if len(versions_by_tenant) == 0:
    raise Exception("Parsed response from Datadog query contains no tenants to check")

  # Compute the highest version by client
  for tenant in versions_by_tenant.keys():
    highest_version = max(versions_by_tenant[tenant]["versions"])
    versions_by_tenant[tenant]["highest"] = highest_version

  # Pretty print the data
  print("Processed versions by tenant:")
  for tenant in versions_by_tenant.keys():
    print(f"tenant: {tenant}")
    print(f"highest: {versions_by_tenant[tenant]["highest"]}")
    print("versions:")
    for version in versions_by_tenant[tenant]["versions"]:
      print(f" - {version}")

  # Get lowest version amongst all the clients
  versions_list = [versions_by_tenant[tenant]["highest"] for tenant in versions_by_tenant]
  lowest_version = str(min(versions_list))

  if lowest_version == "":
    raise Exception(f"Determined Rapptr version is not in the expected format. Returned version: {lowest_version}")

  print(f"Lowest highest production version of Rapptr detected: {lowest_version}")

  with open(os.environ['GITHUB_OUTPUT'], 'a') as fh:
    print(f'HighestLowestProductionRapptrVersion={lowest_version}', file=fh)

if __name__ == "__main__":
  get_rapptr_version_from_datadog()
