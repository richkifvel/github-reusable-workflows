import unittest
import os
from unittest import mock
from main import get_rapptr_version_from_datadog

def get_github_output_file_contents():
  file = open(os.environ["GITHUB_OUTPUT"], "r")
  return file.read().replace("\n", "")

class TestBadDataReturnedByDatadog(unittest.TestCase):
  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_no_tenants_returned(self, mock_datadog_response):
    mock_datadog_response.return_value = {
      "data": {
          "buckets": []
        }
      }
    
    with self.assertRaises(Exception):
      get_rapptr_version_from_datadog()

  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_no_versions_returned_for_a_tenant(self, mock_datadog_response):
    mock_datadog_response.return_value = {
      "data": {
          "buckets": [
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
          ]
        }
      }

    with self.assertRaises(Exception):
      get_rapptr_version_from_datadog()

class TestIntegrationWithGitHubActionsOutput(unittest.TestCase):
  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_run_without_github_output_set(self, mock_datadog_response):
    if 'GITHUB_OUTPUT' in os.environ:
      del os.environ['GITHUB_OUTPUT']

    mock_datadog_response.return_value = {
      "data": {
          "buckets": [
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.53824.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
          ]
        }
      }

    with self.assertRaises(KeyError):
      get_rapptr_version_from_datadog()

class TestTenantAndVersionCombinations(unittest.TestCase):
  def setUp(self):
    os.environ["GITHUB_OUTPUT"] = f"get_rapptr_version/{self._testMethodName}.txt"
    open(os.environ["GITHUB_OUTPUT"], "x")
  
  def tearDown(self):
    if os.path.isfile(os.environ["GITHUB_OUTPUT"]):
      os.remove(os.environ["GITHUB_OUTPUT"])

  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_single_tenant_with_single_version(self, mock_datadog_response):
    expected_file_contents = "HighestLowestProductionRapptrVersion=1.1.53824"

    mock_datadog_response.return_value = {
      "data": {
          "buckets": [
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.53824.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
          ]
        }
      }

    get_rapptr_version_from_datadog()
    actual_file_contents = get_github_output_file_contents()
    self.assertEqual(actual_file_contents, expected_file_contents)

  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_single_tenant_with_multiple_versions(self, mock_datadog_response):
    expected_file_contents = "HighestLowestProductionRapptrVersion=1.1.53837"

    mock_datadog_response.return_value = {
      "data": {
          "buckets": [
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.53824.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.53837.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
          ]
        }
      }

    get_rapptr_version_from_datadog()
    actual_file_contents = get_github_output_file_contents()
    self.assertEqual(actual_file_contents, expected_file_contents)

  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_multiple_tenant_with_single_version_each(self, mock_datadog_response):
    expected_file_contents = "HighestLowestProductionRapptrVersion=1.1.53781"

    mock_datadog_response.return_value = {
      "data": {
          "buckets": [
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.53824.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant2", 
                "@version": "1.1.53781.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
          ]
        }
      }

    get_rapptr_version_from_datadog()
    actual_file_contents = get_github_output_file_contents()
    self.assertEqual(actual_file_contents, expected_file_contents)

  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_multiple_tenant_with_multiple_versions_each(self, mock_datadog_response):
    expected_file_contents = "HighestLowestProductionRapptrVersion=1.1.53824"

    mock_datadog_response.return_value = {
      "data": {
          "buckets": [
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.53824.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.53781.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant2", 
                "@version": "1.1.53837.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant2", 
                "@version": "1.1.53797.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
          ]
        }
      }

    get_rapptr_version_from_datadog()
    actual_file_contents = get_github_output_file_contents()
    self.assertEqual(actual_file_contents, expected_file_contents)

  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_more_tenants_with_more_versions(self, mock_datadog_response):
    expected_file_contents = "HighestLowestProductionRapptrVersion=1.1.53812"

    mock_datadog_response.return_value = {
      "data": {
          "buckets": [
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.53781.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.53837.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant2", 
                "@version": "1.1.53781.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant2", 
                "@version": "1.1.53812.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant3", 
                "@version": "1.1.53824.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant3", 
                "@version": "1.1.53812.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            }
          ]
        }
      }
    
    get_rapptr_version_from_datadog()
    actual_file_contents = get_github_output_file_contents()
    self.assertEqual(actual_file_contents, expected_file_contents)

class TestVersionFormatAndOrdering(unittest.TestCase):
  def setUp(self):
    os.environ["GITHUB_OUTPUT"] = f"get_rapptr_version/{self._testMethodName}.txt"
    open(os.environ["GITHUB_OUTPUT"], "x")
  
  def tearDown(self):
    if os.path.isfile(os.environ["GITHUB_OUTPUT"]):
      os.remove(os.environ["GITHUB_OUTPUT"])

  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_number_of_digits(self, mock_datadog_response):
    expected_file_contents = "HighestLowestProductionRapptrVersion=1.1.1223"

    mock_datadog_response.return_value = {
      "data": {
          "buckets": [
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.123.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.1223.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            }
          ]
        }
      }
    
    get_rapptr_version_from_datadog()
    actual_file_contents = get_github_output_file_contents()
    self.assertEqual(actual_file_contents, expected_file_contents)

  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_non_zero_fourth_component(self, mock_datadog_response):
    expected_file_contents = "HighestLowestProductionRapptrVersion=1.1.123.4"

    mock_datadog_response.return_value = {
      "data": {
          "buckets": [
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.1234.6" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.1234.9" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            }
          ]
        }
      }
    
    with self.assertRaises(Exception):
      get_rapptr_version_from_datadog()

  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_number_of_separators(self, mock_datadog_response):
    expected_file_contents = "HighestLowestProductionRapptrVersion=1.1.123.4"

    mock_datadog_response.return_value = {
      "data": {
          "buckets": [
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.123.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.123.4.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            }
          ]
        }
      }
    
    with self.assertRaises(Exception):
      get_rapptr_version_from_datadog()

  @mock.patch("main.run_datadog_rapptr_version_log_search")
  def test_number_of_digits_and_separators(self, mock_datadog_response):
    expected_file_contents = "HighestLowestProductionRapptrVersion=1.2.123"

    mock_datadog_response.return_value = {
      "data": {
          "buckets": [
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.2.123.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            },
            {
              "by": { 
                "@tenant": "tenant1", 
                "@version": "1.1.123.4.0" 
              },
              "computes": { 
                "c0": 1848.0 
              }
            }
          ]
        }
      }
    
    with self.assertRaises(Exception):
      get_rapptr_version_from_datadog()

if __name__ == "__main__":
    unittest.main()
