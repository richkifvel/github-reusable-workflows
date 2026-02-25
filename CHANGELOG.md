# Changelog

## [3.3.0](https://github.com/fundapps/github-workflows/compare/v3.2.1...v3.3.0) (2026-01-21)


### Features

* **docker:** add GEMFURY_TOKEN and NPM_TOKEN secrets support ([7883aa8](https://github.com/fundapps/github-workflows/commit/7883aa8f643dc6cb0265f574001b9e098ed5ae1b))


### Bug Fixes

* **docker:** rename GEMFURY_TOKEN to GEMFURY_RO_TOKEN ([27648f1](https://github.com/fundapps/github-workflows/commit/27648f11d9b3f86a5f0aa6b4ac3157d25948956e))
* **docker:** use GEMFURY_RO_TOKEN consistently as build arg name ([67406fd](https://github.com/fundapps/github-workflows/commit/67406fdd32e9634db748c983c99c8f66ca02d179))

## [3.2.1](https://github.com/fundapps/github-workflows/compare/v3.2.0...v3.2.1) (2026-01-16)


### Bug Fixes

* make hmnd action use uv for updates ([f51a804](https://github.com/fundapps/github-workflows/commit/f51a80400d45ed492aacad5f31640d6945589d20))
* my life ([29548a2](https://github.com/fundapps/github-workflows/commit/29548a24c5d2d4e5752bddb3431a3fd357a29b5d))

## [3.2.0](https://github.com/fundapps/github-workflows/compare/v3.1.0...v3.2.0) (2026-01-08)


### Features

* add link to the failing gh action run url to `notify-slack` action ([#302](https://github.com/fundapps/github-workflows/issues/302)) ([ac605fb](https://github.com/fundapps/github-workflows/commit/ac605fb1fc715551e0b0d9bf22bcc3643d1aad8b))

## [3.1.0](https://github.com/fundapps/github-workflows/compare/v3.0.0...v3.1.0) (2025-12-03)


### Features

* provide single platform for docker Test steps ([#300](https://github.com/fundapps/github-workflows/issues/300)) ([e8c5006](https://github.com/fundapps/github-workflows/commit/e8c50067f0b3d5718503a81619b36569214d7663))

## [3.0.0](https://github.com/fundapps/github-workflows/compare/v2.16.1...v3.0.0) (2025-12-02)


### ⚠ BREAKING CHANGES

* required commit-sha input for docker builds ([#298](https://github.com/fundapps/github-workflows/issues/298))

### Features

* required commit-sha input for docker builds ([#298](https://github.com/fundapps/github-workflows/issues/298)) ([b86eb0c](https://github.com/fundapps/github-workflows/commit/b86eb0c16e92ad145bb98fbc8d578c3ae95b99ee))

## [2.16.1](https://github.com/fundapps/github-workflows/compare/v2.16.0...v2.16.1) (2025-10-08)


### Reverts

* removing has this changed from the common workflows ([#295](https://github.com/fundapps/github-workflows/issues/295)) ([6de5928](https://github.com/fundapps/github-workflows/commit/6de59288d8ce47523a35da24612b016d8c700619))

## [2.16.0](https://github.com/fundapps/github-workflows/compare/v2.15.0...v2.16.0) (2025-10-08)


### Features

* add has-this-changed action (again) ([#292](https://github.com/fundapps/github-workflows/issues/292)) ([daa202b](https://github.com/fundapps/github-workflows/commit/daa202b1be8caebdfbb213e64558d77c7204aa99))


### Reverts

* "feat: add/migrate has-this-changed action" ([#293](https://github.com/fundapps/github-workflows/issues/293)) ([fdb02b5](https://github.com/fundapps/github-workflows/commit/fdb02b5810207f72f78242df212345b18703843e))

## [2.15.0](https://github.com/fundapps/github-workflows/compare/v2.14.0...v2.15.0) (2025-10-08)


### Features

* add/migrate has-this-changed action ([#290](https://github.com/fundapps/github-workflows/issues/290)) ([3f123c1](https://github.com/fundapps/github-workflows/commit/3f123c1110786b4b15f97c217d61a1af375b2163))

## [2.14.0](https://github.com/fundapps/github-workflows/compare/v2.13.0...v2.14.0) (2025-10-08)


### Features

* support Docker push to GitHub Container Registry ([#288](https://github.com/fundapps/github-workflows/issues/288)) ([1bd46c7](https://github.com/fundapps/github-workflows/commit/1bd46c7e6b3127a9f68fd7ee1ad3995d3d90322b))

## [2.13.0](https://github.com/fundapps/github-workflows/compare/v2.12.1...v2.13.0) (2025-08-20)


### Features

* allow overriding version in calculate tag action ([#287](https://github.com/fundapps/github-workflows/issues/287)) ([7943bc1](https://github.com/fundapps/github-workflows/commit/7943bc1ff7eb969295aa2da9f388450a672bf57e))
* timed merge block ([66fbf15](https://github.com/fundapps/github-workflows/commit/66fbf153353081fc494e1395288485d5ea768471))

## [2.12.1](https://github.com/fundapps/github-workflows/compare/v2.12.0...v2.12.1) (2025-07-08)


### Bug Fixes

* only check directories for folder.meta.yaml in windmill deploy GitHub Action ([#281](https://github.com/fundapps/github-workflows/issues/281)) ([5e2ebb2](https://github.com/fundapps/github-workflows/commit/5e2ebb2281a78acf345b366a888aff273b5c4d26))

## [2.12.0](https://github.com/fundapps/github-workflows/compare/v2.11.0...v2.12.0) (2025-05-28)


### Features

* add `spike` as a valid conventional commit task type ([#279](https://github.com/fundapps/github-workflows/issues/279)) ([0333bc1](https://github.com/fundapps/github-workflows/commit/0333bc1346d1af89af0530a74b4c4f666156cafa))
* add webhook for g-frontend ([#277](https://github.com/fundapps/github-workflows/issues/277)) ([854985a](https://github.com/fundapps/github-workflows/commit/854985a6869c6f21c5d9942a386ac041bf1f7fa9))

## [2.11.0](https://github.com/fundapps/github-workflows/compare/v2.10.2...v2.11.0) (2025-05-08)


### Features

* add optional source directory parameter ([6edef40](https://github.com/fundapps/github-workflows/commit/6edef40807b1fbc063f30124b0a0d6400f413fb8))
* new action for creating a dx deployment ([#276](https://github.com/fundapps/github-workflows/issues/276)) ([c8fc423](https://github.com/fundapps/github-workflows/commit/c8fc42394a29c756fe28ea03bb0e8ae0ce8b63b8))

## [2.10.2](https://github.com/fundapps/github-workflows/compare/v2.10.1...v2.10.2) (2025-03-28)


### Bug Fixes

* bump tj-actions changed files to latest ([0166ad4](https://github.com/fundapps/github-workflows/commit/0166ad433efb7e22054a978d3ccdfa62fe2e10b5))
* bump tj-actions/changed-files as it was compromised ([ab57234](https://github.com/fundapps/github-workflows/commit/ab57234aa2f20a219a22612fe7e382aeed16ae28))
* bump tj-actions/changed-files as it was compromised ([502ed4a](https://github.com/fundapps/github-workflows/commit/502ed4afe8c1911b40013036a7895d754a55ebae))


### Performance Improvements

* don't clone the whole repo when checking tags ([#272](https://github.com/fundapps/github-workflows/issues/272)) ([c9f2acf](https://github.com/fundapps/github-workflows/commit/c9f2acf59a91ba0e3d207d7ce014d6b800a6a5be))

## [2.10.1](https://github.com/fundapps/github-workflows/compare/v2.10.0...v2.10.1) (2025-03-14)


### Bug Fixes

* set prerelease flag on S3 ([#267](https://github.com/fundapps/github-workflows/issues/267)) ([0d9da5f](https://github.com/fundapps/github-workflows/commit/0d9da5fe5ae610f3fe997c2e06e808a2faea26ce))

## [2.10.0](https://github.com/fundapps/github-workflows/compare/v2.9.2...v2.10.0) (2025-03-13)


### Features

* 💚 Add option to force pre-release tag on artifact ([#265](https://github.com/fundapps/github-workflows/issues/265)) ([593c214](https://github.com/fundapps/github-workflows/commit/593c214e6131445c9afaa92753a4c966c0b76dc1))

## [2.9.2](https://github.com/fundapps/github-workflows/compare/v2.9.1...v2.9.2) (2025-02-25)


### Bug Fixes

* swap deployment role ([#263](https://github.com/fundapps/github-workflows/issues/263)) ([fea0a72](https://github.com/fundapps/github-workflows/commit/fea0a7238a66d5d5859de3e83bd7ebb29b196815))

## [2.9.1](https://github.com/fundapps/github-workflows/compare/v2.9.0...v2.9.1) (2025-02-21)


### Bug Fixes

* 💚 Avoid pipe-failure issue with the previous tag action ([f5ed267](https://github.com/fundapps/github-workflows/commit/f5ed267cee284777dcb5c7df709993da88c06431))

## [2.9.0](https://github.com/fundapps/github-workflows/compare/v2.8.0...v2.9.0) (2025-02-10)


### Features

* warn when no tag found ([#259](https://github.com/fundapps/github-workflows/issues/259)) ([014459f](https://github.com/fundapps/github-workflows/commit/014459f29c243b9810d40e7bb31b4a90196ed7a9))

## [2.8.0](https://github.com/fundapps/github-workflows/compare/v2.7.0...v2.8.0) (2025-02-10)


### Features

* step to get previous tag ([#257](https://github.com/fundapps/github-workflows/issues/257)) ([638f395](https://github.com/fundapps/github-workflows/commit/638f395e2ec699313bb861c030ff75a2bb03108d))

## [2.7.0](https://github.com/fundapps/github-workflows/compare/v2.6.0...v2.7.0) (2025-01-28)


### Features

* :sparkles: Add shared tag action ([01e911a](https://github.com/fundapps/github-workflows/commit/01e911adf1a7c9841f3fc37924a6a54fb8d015d0))
* add default branch arg ([825bf00](https://github.com/fundapps/github-workflows/commit/825bf005ab8c8625cd55cadbc382637b7394fc60))

## [2.6.0](https://github.com/fundapps/github-workflows/compare/v2.5.0...v2.6.0) (2025-01-16)


### Features

* allow docker testing step ([#253](https://github.com/fundapps/github-workflows/issues/253)) ([4f4efed](https://github.com/fundapps/github-workflows/commit/4f4efeda38f61fa63a2fc4c5702bb25863f1367b))

## [2.5.0](https://github.com/fundapps/github-workflows/compare/v2.4.0...v2.5.0) (2025-01-16)


### Features

* scope labels from PR title ([#251](https://github.com/fundapps/github-workflows/issues/251)) ([559a9c2](https://github.com/fundapps/github-workflows/commit/559a9c2e8aab050f7f4a216e17ca73ccce1a1077))

## [2.4.0](https://github.com/fundapps/github-workflows/compare/v2.3.1...v2.4.0) (2024-12-13)


### Features

* enable docker build summary ([#245](https://github.com/fundapps/github-workflows/issues/245)) ([53fc574](https://github.com/fundapps/github-workflows/commit/53fc574a72b9ac6973f6acf470ed1cb2adefe90b))

## [2.3.1](https://github.com/fundapps/github-workflows/compare/v2.3.0...v2.3.1) (2024-12-11)


### Bug Fixes

* port pr comments duplicating comments ([fc22b4d](https://github.com/fundapps/github-workflows/commit/fc22b4d4b333a674b1f3eb85e670bf14c76a9b12))
* spaces ([0e24bda](https://github.com/fundapps/github-workflows/commit/0e24bda03bead042e5c24cd8dccf7322299ce227))

## [2.3.0](https://github.com/fundapps/github-workflows/compare/v2.2.0...v2.3.0) (2024-12-10)


### Features

* allow using serverless fork for validation ([#241](https://github.com/fundapps/github-workflows/issues/241)) ([af97c95](https://github.com/fundapps/github-workflows/commit/af97c9502590809be31e4020a3ca5796139b5fd1))

## [2.2.0](https://github.com/fundapps/github-workflows/compare/v2.1.0...v2.2.0) (2024-12-03)


### Features

* new comment action ([#236](https://github.com/fundapps/github-workflows/issues/236)) ([638b7e6](https://github.com/fundapps/github-workflows/commit/638b7e6a07f8400d8e80190cc7f830d51a23b852))

## [2.1.0](https://github.com/fundapps/github-workflows/compare/v2.0.1...v2.1.0) (2024-11-12)


### Features

* allow docker cache to be disabled by flag ([#230](https://github.com/fundapps/github-workflows/issues/230)) ([152fc2c](https://github.com/fundapps/github-workflows/commit/152fc2c2080a952409cb684a2c396d096b44c3a7))
* check conventional commit title ([94aabd2](https://github.com/fundapps/github-workflows/commit/94aabd234209d784ce939296f57fa7b632f3fd5c))

## [2.0.1](https://github.com/fundapps/github-workflows/compare/v2.0.0...v2.0.1) (2024-11-08)


### Bug Fixes

* port pr comments from failing ([9328ffd](https://github.com/fundapps/github-workflows/commit/9328ffd3fdae55626039383d791cf997ef6205ec))
* use var name because this is gross ([#233](https://github.com/fundapps/github-workflows/issues/233)) ([749ed41](https://github.com/fundapps/github-workflows/commit/749ed417acb44d28f6217f7f7166e36be174cfcf))

## [2.0.0](https://github.com/fundapps/github-workflows/compare/v1.21.4...v2.0.0) (2024-10-31)


### ⚠ BREAKING CHANGES

* don't yor tag with git_commit

### Features

* don't yor tag with git_commit ([3b84255](https://github.com/fundapps/github-workflows/commit/3b84255f324127b9603261df2bd39afeaabc7360))

## [1.21.4](https://github.com/fundapps/github-workflows/compare/v1.21.3...v1.21.4) (2024-10-18)


### Bug Fixes

* fix port pr comments action ([#225](https://github.com/fundapps/github-workflows/issues/225)) ([e5a502d](https://github.com/fundapps/github-workflows/commit/e5a502d1eee28dc954a3bd36e8f1fbbc3b439086))

## [1.21.3](https://github.com/fundapps/github-workflows/compare/v1.21.2...v1.21.3) (2024-10-11)


### Bug Fixes

* meaningless Readme change ([#223](https://github.com/fundapps/github-workflows/issues/223)) ([c7a38b6](https://github.com/fundapps/github-workflows/commit/c7a38b6d626f0a929fbeabfcc7b3ec778f6f4797))

## [1.21.2](https://github.com/fundapps/github-workflows/compare/v1.21.1...v1.21.2) (2024-10-10)


### Bug Fixes

* use cd for venv ([927f002](https://github.com/fundapps/github-workflows/commit/927f0026df573f7635fd9b161e53735f67468425))
* use venv for python steps ([16bdc1d](https://github.com/fundapps/github-workflows/commit/16bdc1d17aaadcd8ce01e3e93f26257216f237c6))

## [1.21.1](https://github.com/fundapps/github-workflows/compare/v1.21.0...v1.21.1) (2024-10-03)


### Bug Fixes

* allow multiline strings for title and text ([15fe5dc](https://github.com/fundapps/github-workflows/commit/15fe5dcce5eb08da0aedd31094e529abe2041f48))

## [1.21.0](https://github.com/fundapps/github-workflows/compare/v1.20.0...v1.21.0) (2024-10-03)


### Features

* :sparkles: add slack notification action ([38893a0](https://github.com/fundapps/github-workflows/commit/38893a0ca2a93c555b9fd49d08b36d9283f2baf1))
* consolidated setup-hmnd composable action ([#205](https://github.com/fundapps/github-workflows/issues/205)) ([06ffe5f](https://github.com/fundapps/github-workflows/commit/06ffe5fc036df2f4892868792890471fe20c2c04))

## [1.20.0](https://github.com/fundapps/github-workflows/compare/v1.19.3...v1.20.0) (2024-09-19)


### Features

* Support extra tag when building docker image ([#203](https://github.com/fundapps/github-workflows/issues/203)) ([21ad4d2](https://github.com/fundapps/github-workflows/commit/21ad4d24bebfef2457aa67c593cdc8ee36046331))

## [1.19.3](https://github.com/fundapps/github-workflows/compare/v1.19.2...v1.19.3) (2024-09-19)


### Bug Fixes

* update windmill installation ([5c495c0](https://github.com/fundapps/github-workflows/commit/5c495c01b68d1a82e74816483db32975fcb6f492))

## [1.19.2](https://github.com/fundapps/github-workflows/compare/v1.19.1...v1.19.2) (2024-09-17)


### Bug Fixes

* only run pr comment on pull request ([#198](https://github.com/fundapps/github-workflows/issues/198)) ([b1deae9](https://github.com/fundapps/github-workflows/commit/b1deae9cfd4d72b68b94a96619c0898d1083f8e7))

## [1.19.1](https://github.com/fundapps/github-workflows/compare/v1.19.0...v1.19.1) (2024-09-16)


### Bug Fixes

* validation to ensure the identifiers exist ([#196](https://github.com/fundapps/github-workflows/issues/196)) ([b3dbf9b](https://github.com/fundapps/github-workflows/commit/b3dbf9b297f0111700a4acd928e2b2abe1ea1841))

## [1.19.0](https://github.com/fundapps/github-workflows/compare/v1.18.0...v1.19.0) (2024-09-13)


### Features

* evaluate golden path component structure in port check ([#190](https://github.com/fundapps/github-workflows/issues/190)) ([21422e4](https://github.com/fundapps/github-workflows/commit/21422e456c8067f356bc87cd69cb46946cd9e09f))

## [1.18.0](https://github.com/fundapps/github-workflows/compare/v1.17.1...v1.18.0) (2024-09-12)


### Features

* update port-pr-comments.yml to output scorecards ([#193](https://github.com/fundapps/github-workflows/issues/193)) ([b5e0231](https://github.com/fundapps/github-workflows/commit/b5e0231294cd1830fed82dd618cb775f1242bfae))

## [1.17.1](https://github.com/fundapps/github-workflows/compare/v1.17.0...v1.17.1) (2024-09-11)


### Bug Fixes

* do not post port comments if dir is just src ([#191](https://github.com/fundapps/github-workflows/issues/191)) ([6202f63](https://github.com/fundapps/github-workflows/commit/6202f63f8803b93d7f174a85c7b09339ac9c269b))

## [1.17.0](https://github.com/fundapps/github-workflows/compare/v1.16.1...v1.17.0) (2024-09-09)


### Features

* port pr comments ([600165a](https://github.com/fundapps/github-workflows/commit/600165a6ecc0f93d993092de1466ea6f3a4cefd9))

## [1.16.1](https://github.com/fundapps/github-workflows/compare/v1.16.0...v1.16.1) (2024-07-31)


### Bug Fixes

* use node 22 when validating serverless ([241a11a](https://github.com/fundapps/github-workflows/commit/241a11a43476270dddfec326ca55318e6ff2275c))

## [1.16.0](https://github.com/fundapps/github-workflows/compare/v1.15.1...v1.16.0) (2024-06-17)


### Features

* support for hammon common deployment role ([20ef5db](https://github.com/fundapps/github-workflows/commit/20ef5db99ed900d20b1d3d2c75a2a5613ff82b15))

## [1.15.1](https://github.com/fundapps/github-workflows/compare/v1.15.0...v1.15.1) (2024-05-31)


### Bug Fixes

* port service identifiers are lowercase ([69ada81](https://github.com/fundapps/github-workflows/commit/69ada81bfacfcee4b599a18aaa9de34d3537a64a))

## [1.15.0](https://github.com/fundapps/github-workflows/compare/v1.14.0...v1.15.0) (2024-05-14)


### Features

* Create shared Github Deploy Failure Slack Monitor ([#174](https://github.com/fundapps/github-workflows/issues/174)) ([f2af9fe](https://github.com/fundapps/github-workflows/commit/f2af9fe6fe1a199818e9954f4260708eabccc3b3))


### Bug Fixes

* allow demo name as input for shared workflow ([cb53df2](https://github.com/fundapps/github-workflows/commit/cb53df229b4dcda3efaf37c08a6cb95a8ad80f1c))

## [1.14.0](https://github.com/fundapps/github-workflows/compare/v1.13.3...v1.14.0) (2024-04-17)


### Features

* create port entity for a hammond release ([e3bfbe6](https://github.com/fundapps/github-workflows/commit/e3bfbe6a4c8fec1017f85ba97871a7c1e23f2426))
* specify it's a Hammond Release ([7494279](https://github.com/fundapps/github-workflows/commit/7494279bc1ed63358bbf5b7907a0813329e5df49))

## [1.13.3](https://github.com/fundapps/github-workflows/compare/v1.13.2...v1.13.3) (2024-04-11)


### Bug Fixes

* update validate serverless to new reader lambda ([f407ddc](https://github.com/fundapps/github-workflows/commit/f407ddc13770f2983034dc0f81572aaaaa4d7117))

## [1.13.2](https://github.com/fundapps/github-workflows/compare/v1.13.1...v1.13.2) (2024-03-18)


### Bug Fixes

* allow lambda zip to match hammond zip ([9b9dfa3](https://github.com/fundapps/github-workflows/commit/9b9dfa31c89faf4e065f64b64b3722ad263734a7))

## [1.13.1](https://github.com/fundapps/github-workflows/compare/v1.13.0...v1.13.1) (2024-03-15)


### Bug Fixes

* strip numbers from assumed role ([e17617f](https://github.com/fundapps/github-workflows/commit/e17617f51059fb6f67eab43ebc99d851b1f7cff3))

## [1.13.0](https://github.com/fundapps/github-workflows/compare/v1.12.0...v1.13.0) (2024-03-15)


### Features

* rapptr monorepo docker ([f21d013](https://github.com/fundapps/github-workflows/commit/f21d013e5607101e8f38315c1daa8090a4bdfb57))

## [1.12.0](https://github.com/fundapps/github-workflows/compare/v1.11.0...v1.12.0) (2024-03-14)


### Features

* create-hammond-artifact ([10cc569](https://github.com/fundapps/github-workflows/commit/10cc5693ea1d9dda654867c30ba65e421cd775bb))

## [1.11.0](https://github.com/fundapps/github-workflows/compare/v1.10.0...v1.11.0) (2024-03-13)


### Features

* pull tenant catalog in validate step ([2714d22](https://github.com/fundapps/github-workflows/commit/2714d22680598b1a51bf28019c32717b548648fc))


### Bug Fixes

* remove env var usage from python ([eed5565](https://github.com/fundapps/github-workflows/commit/eed55659c1e423fbc57c958f0f7b383a572afe00))
* tenant as a string ([68131f1](https://github.com/fundapps/github-workflows/commit/68131f1d1ac505dfcdeb0db6a20e54bd0f522ce5))

## [1.10.0](https://github.com/fundapps/github-workflows/compare/v1.9.0...v1.10.0) (2024-03-08)


### Features

* release to gemfury ([3efb168](https://github.com/fundapps/github-workflows/commit/3efb168b35a1285488590b66791522b3d4f2eba2))

## [1.9.0](https://github.com/fundapps/github-workflows/compare/v1.8.0...v1.9.0) (2024-02-27)


### Features

* hmnd cli cmd on github action ([0c0954b](https://github.com/fundapps/github-workflows/commit/0c0954bb173a629035d12c5a64a7695bd34d8b4e))


### Bug Fixes

* triple backtick ([5d187fc](https://github.com/fundapps/github-workflows/commit/5d187fce4b62650e70538cd858955518088a5dbb))
* triple backtick!! ([5aa5337](https://github.com/fundapps/github-workflows/commit/5aa5337d4adfe17926993f9c8e5973acb539195b))

## [1.8.0](https://github.com/fundapps/github-workflows/compare/v1.7.2...v1.8.0) (2024-02-13)


### Features

* add has-this-changed to windmill shared workflow ([#149](https://github.com/fundapps/github-workflows/issues/149)) ([52d6403](https://github.com/fundapps/github-workflows/commit/52d6403267a7d2720b42f6ac88e5193c81746919))

## [1.7.2](https://github.com/fundapps/github-workflows/compare/v1.7.1...v1.7.2) (2024-02-01)


### Bug Fixes

* don't overwrite the file I want ([7424620](https://github.com/fundapps/github-workflows/commit/7424620b00a959923090fc3601d4e87187d0b994))

## [1.7.1](https://github.com/fundapps/github-workflows/compare/v1.7.0...v1.7.1) (2024-02-01)


### Bug Fixes

* fewer windmill opinions ([e56090a](https://github.com/fundapps/github-workflows/commit/e56090aa55bea68d287be283e795e5656832f69a))

## [1.7.0](https://github.com/fundapps/github-workflows/compare/v1.6.2...v1.7.0) (2024-02-01)


### Features

* block deploys to prod from unprotected branches ([70b0c59](https://github.com/fundapps/github-workflows/commit/70b0c595b37666597daf591ab4608ae0cc485127))

## [1.6.2](https://github.com/fundapps/github-workflows/compare/v1.6.1...v1.6.2) (2024-02-01)


### Bug Fixes

* make dashes an underscore for repos containing dashes ([#140](https://github.com/fundapps/github-workflows/issues/140)) ([ec02f75](https://github.com/fundapps/github-workflows/commit/ec02f75bafeb5932639831f1756c399784a9eb53))

## [1.6.1](https://github.com/fundapps/github-workflows/compare/v1.6.0...v1.6.1) (2024-02-01)


### Bug Fixes

* windmill deploy user as owner of folder ([#138](https://github.com/fundapps/github-workflows/issues/138)) ([e9dd97c](https://github.com/fundapps/github-workflows/commit/e9dd97cc6ccdabfd426ca884b39705b6b76a7912))

## [1.6.0](https://github.com/fundapps/github-workflows/compare/v1.5.0...v1.6.0) (2024-01-25)


### Features

* extend deployer to prod ([df1853f](https://github.com/fundapps/github-workflows/commit/df1853f667473043ed76de085f42b4bd0418024f))
* get windmill secret from ssm ([64052d2](https://github.com/fundapps/github-workflows/commit/64052d29c36a020730c622da464ad8f688083176))
* windmill.yml config ([8ce66b2](https://github.com/fundapps/github-workflows/commit/8ce66b2bd5999c9562a936ed332c31ab7c1021f0))


### Bug Fixes

* decrypt the parameter ([88245c3](https://github.com/fundapps/github-workflows/commit/88245c3bd3a5a0aaae9507f2e6e5823b4e4c6990))
* exclude everything else ([c09b9f2](https://github.com/fundapps/github-workflows/commit/c09b9f2e237dcdea564028fb9bf4f249fbb9d358))
* latest cli ([b401c60](https://github.com/fundapps/github-workflows/commit/b401c6096bfcc516f21b0f53f07542cd3c8e3d3f))
* session name ([cbc3249](https://github.com/fundapps/github-workflows/commit/cbc3249f6ee5225ded5079e1267d59eeba319be9))
* specify permissions ([28009eb](https://github.com/fundapps/github-workflows/commit/28009eb3047fcea8b4b1eb7469afb97a3b418087))
* test this ([ac2c312](https://github.com/fundapps/github-workflows/commit/ac2c312943a8f38c05a9a7aa5aea48cebc0e57c4))
* token from env ([c1fa7d0](https://github.com/fundapps/github-workflows/commit/c1fa7d03dfd63ff07917a4444dd1b6dc2ef07371))

## [1.5.0](https://github.com/fundapps/github-workflows/compare/v1.4.1...v1.5.0) (2024-01-22)


### Features

* windmill deploy shared workflow ([2d95139](https://github.com/fundapps/github-workflows/commit/2d951399a4a8798ff678556905617a36dcf6c703))
* windmill shared workflow for deploying ([d582c62](https://github.com/fundapps/github-workflows/commit/d582c62ae043fba476af746fa224b921f939ea03))


### Bug Fixes

* deno install ([cc0ee82](https://github.com/fundapps/github-workflows/commit/cc0ee8229a4cf85c656c95f7548415dd7f1a1891))
* test secret name ([992efa8](https://github.com/fundapps/github-workflows/commit/992efa83d5323b5867ba44438f0d19eb1e6778a5))

## [1.4.1](https://github.com/fundapps/github-workflows/compare/v1.4.0...v1.4.1) (2023-12-12)


### Bug Fixes

* add dependabot[bot] to risk register checker ([#132](https://github.com/fundapps/github-workflows/issues/132)) ([f29cef2](https://github.com/fundapps/github-workflows/commit/f29cef28c87ba887a5abafa50bb602642baf8727))
* ignore missing TimeoutSeconds if in a branch of a StepFunction ([#133](https://github.com/fundapps/github-workflows/issues/133)) ([f947899](https://github.com/fundapps/github-workflows/commit/f947899a976e57f2ab447af99034818ef008422c))
* use python3.11 ([f03ad4c](https://github.com/fundapps/github-workflows/commit/f03ad4c571d5b4e7c2a0e5aff52bebae3c2489b4))

## [1.4.0](https://github.com/fundapps/github-workflows/compare/v1.3.12...v1.4.0) (2023-11-06)


### Features

* check PR descriptions for risk register links ([3579629](https://github.com/fundapps/github-workflows/commit/3579629471f392af383cac3fcf8ba489d02d5346))


### Bug Fixes

* catch is Catch ([#125](https://github.com/fundapps/github-workflows/issues/125)) ([fd94aa2](https://github.com/fundapps/github-workflows/commit/fd94aa27a9c4469e82eb0d0eaae9138945a0b478))
* convert *.yaml files to JSON too ([#123](https://github.com/fundapps/github-workflows/issues/123)) ([51d5e27](https://github.com/fundapps/github-workflows/commit/51d5e27ec56deff9517c57259fc475be0ebbc862))
* correct Retry and Catch type checking - arrays not objects ([#124](https://github.com/fundapps/github-workflows/issues/124)) ([db4e885](https://github.com/fundapps/github-workflows/commit/db4e8856ebbb0e219dfe4a6d6870e9e64d81c86b))
* ingore TakeoverPanels repo for Risk Register check ([#126](https://github.com/fundapps/github-workflows/issues/126)) ([3fb5b23](https://github.com/fundapps/github-workflows/commit/3fb5b235b06ec8e12a1a78646f5ee007af81bfd9))
* pass values in as environment variables ([#122](https://github.com/fundapps/github-workflows/issues/122)) ([a3b099d](https://github.com/fundapps/github-workflows/commit/a3b099db82ebff99ec3e2fdaf779a6f72bf14f61))

## [1.3.12](https://github.com/fundapps/github-workflows/compare/v1.3.11...v1.3.12) (2023-10-03)


### Bug Fixes

* empty tag_name ([#118](https://github.com/fundapps/github-workflows/issues/118)) ([657ccce](https://github.com/fundapps/github-workflows/commit/657cccea55cc7aa2a1322a2d2315de0ac517db99))

## [1.3.11](https://github.com/fundapps/github-workflows/compare/v1.3.10...v1.3.11) (2023-09-29)


### Bug Fixes

* conditional input-number for rapptr pr ([33241eb](https://github.com/fundapps/github-workflows/commit/33241ebf462ad236682522a42ea4fc0d43027735))
* did not commit input ([2e5a24a](https://github.com/fundapps/github-workflows/commit/2e5a24ade4801d30f571bf1ff5fc806cc7b36c96))
* rename input ([c54685a](https://github.com/fundapps/github-workflows/commit/c54685a31212abca19ff4d36ac3122d98a10ec2b))

## [1.3.10](https://github.com/fundapps/github-workflows/compare/v1.3.9...v1.3.10) (2023-09-28)


### Bug Fixes

* do not run action on main or master ([f5b73ba](https://github.com/fundapps/github-workflows/commit/f5b73ba8911a19754bb144f7af2e7b508c50eac9))

## [1.3.9](https://github.com/fundapps/github-workflows/compare/v1.3.8...v1.3.9) (2023-09-27)


### Bug Fixes

* improve YAML path handling ([9a26a3b](https://github.com/fundapps/github-workflows/commit/9a26a3beab45deecc53c68d81616606a6cacbeb5))

## [1.3.8](https://github.com/fundapps/github-workflows/compare/v1.3.7...v1.3.8) (2023-09-27)


### Bug Fixes

* add root path for YAML files ([dca27b1](https://github.com/fundapps/github-workflows/commit/dca27b1c0ce33b961f7b1f00a941e8527a4a8762))

## [1.3.7](https://github.com/fundapps/github-workflows/compare/v1.3.6...v1.3.7) (2023-09-27)


### Bug Fixes

* invalid Retry.ErrorEquals syntax ([f419d4c](https://github.com/fundapps/github-workflows/commit/f419d4cdf903535412b1430e0f35dd6c25f06cc6))

## [1.3.6](https://github.com/fundapps/github-workflows/compare/v1.3.5...v1.3.6) (2023-09-27)


### Bug Fixes

* support specifying custom patterns for Step Function paths ([936cb00](https://github.com/fundapps/github-workflows/commit/936cb00709722534e8ef01b8173f8aa3a09bfc75))

## [1.3.5](https://github.com/fundapps/github-workflows/compare/v1.3.4...v1.3.5) (2023-09-27)


### Bug Fixes

* logic ([dadc2b1](https://github.com/fundapps/github-workflows/commit/dadc2b1362010bf5edd73da8c3d874f85f0e442c))

## [1.3.4](https://github.com/fundapps/github-workflows/compare/v1.3.3...v1.3.4) (2023-09-27)


### Bug Fixes

* default version ([1deec7a](https://github.com/fundapps/github-workflows/commit/1deec7acdbe7bc7c4c17e371d9f1a0fd40292f42))

## [1.3.3](https://github.com/fundapps/github-workflows/compare/v1.3.2...v1.3.3) (2023-09-27)


### Bug Fixes

* don't use template expression in description ([689e837](https://github.com/fundapps/github-workflows/commit/689e8373dbcb4c5193fa67002bfd7706ac96f5d0))

## [1.3.2](https://github.com/fundapps/github-workflows/compare/v1.3.1...v1.3.2) (2023-09-27)


### Bug Fixes

* syntax for GitHub Action ([1dbdece](https://github.com/fundapps/github-workflows/commit/1dbdecebbea5475743e36165e7a2800c9cab9b10))

## [1.3.1](https://github.com/fundapps/github-workflows/compare/v1.3.0...v1.3.1) (2023-09-27)


### Bug Fixes

* improve step function checker code quality ([#104](https://github.com/fundapps/github-workflows/issues/104)) ([08ff3cb](https://github.com/fundapps/github-workflows/commit/08ff3cb8d0c0150c99ab1c4ebcfac48704a90410))

## [1.3.0](https://github.com/fundapps/github-workflows/compare/v1.2.0...v1.3.0) (2023-09-26)


### Features

* run yor only if tf changes ([c831170](https://github.com/fundapps/github-workflows/commit/c831170ce74196192583cbc867f484088cf5c873))


### Bug Fixes

* yor id not needed ([0d66a71](https://github.com/fundapps/github-workflows/commit/0d66a71a5fd530bb0c7dcf863c35d85d2214c3b0))

## [1.2.0](https://github.com/fundapps/github-workflows/compare/v1.1.1...v1.2.0) (2023-09-22)


### Features

* create step function checks ([#96](https://github.com/fundapps/github-workflows/issues/96)) ([dfb81c7](https://github.com/fundapps/github-workflows/commit/dfb81c7f310a821d24040f42672e670a94e47080))


### Bug Fixes

* output tag_name from release-please ([#100](https://github.com/fundapps/github-workflows/issues/100)) ([7ebc4f9](https://github.com/fundapps/github-workflows/commit/7ebc4f965acd60ef87f5f4287fa79a69acb8039e))
* output tag_name from release-please ([#101](https://github.com/fundapps/github-workflows/issues/101)) ([7431a08](https://github.com/fundapps/github-workflows/commit/7431a08b2132ac7c0a5b368873be117520fe7d44))
* output tag_name from release-please ([#98](https://github.com/fundapps/github-workflows/issues/98)) ([1b5598b](https://github.com/fundapps/github-workflows/commit/1b5598b95aa1112ed1203159b081150811dc657d))
* output tag_name from release-please ([#99](https://github.com/fundapps/github-workflows/issues/99)) ([00478ab](https://github.com/fundapps/github-workflows/commit/00478ab6d470b7feb4a3723c0a7f79c144e47691))

## [1.1.1](https://github.com/fundapps/github-workflows/compare/v1.1.0...v1.1.1) (2023-09-21)


### Bug Fixes

* quotes not needed ([a3fae28](https://github.com/fundapps/github-workflows/commit/a3fae288c6fed7d77016b08b1e4cf958543d3b68))

## [1.1.0](https://github.com/fundapps/github-workflows/compare/v1.0.0...v1.1.0) (2023-09-21)


### Features

* release comment for beta deploys on PRs ([15748a0](https://github.com/fundapps/github-workflows/commit/15748a0868e87073f045136f461dc6acba80a5eb))

## 1.0.0 (2023-09-13)


### ⚠ BREAKING CHANGES

* implement release please

### Features

* add build args support ([#60](https://github.com/fundapps/github-workflows/issues/60)) ([aac70c2](https://github.com/fundapps/github-workflows/commit/aac70c2976f4f176f972f466bb106a9faf528d96))
* add new readme github workflows ([ff19eb9](https://github.com/fundapps/github-workflows/commit/ff19eb96bf09aba94f7a4a9132cf75ae82891f4a))
* implement release please ([d39579a](https://github.com/fundapps/github-workflows/commit/d39579ae7cb11a3051b68953061254248e2c34bc))
* implement release please ([58685b7](https://github.com/fundapps/github-workflows/commit/58685b7518615e954079bfd4aa04fad92b8fddfa))
* reusable workflow for serverless validate ([e4f3c0d](https://github.com/fundapps/github-workflows/commit/e4f3c0d9d72f3573fcecc81a0877270469f7b1ed))
* yor shared workflow ([234df0d](https://github.com/fundapps/github-workflows/commit/234df0dd860852b8884e2de3aa31e8a6a8b4e636))


### Bug Fixes

* add [skip ci] to yor commit message ([#74](https://github.com/fundapps/github-workflows/issues/74)) ([3c5414c](https://github.com/fundapps/github-workflows/commit/3c5414c6f4143d64fcd53b8526f9770d231c9070))
* bad yml ([ea5ea16](https://github.com/fundapps/github-workflows/commit/ea5ea160bac73f2e6ad25f342a9fa76a418dc096))
* copy paste fail ([3243572](https://github.com/fundapps/github-workflows/commit/3243572fcf964dfcc55646e12a7a6c476d8171f8))
* don't block release please releases ([6abf903](https://github.com/fundapps/github-workflows/commit/6abf9032666487c92b0d5ddd68ce65e8a262a83f))
* skip_ci clashes with GHA ([f43d352](https://github.com/fundapps/github-workflows/commit/f43d3523de55f8a73262a0586cb8a21245a14d4d))
* use default token ([5e49fc7](https://github.com/fundapps/github-workflows/commit/5e49fc7671e2f0b58ef1db8334d0d44359ae73ee))
* use ResultPath for verifier output instead of OutputPath ([0f49c23](https://github.com/fundapps/github-workflows/commit/0f49c236f00df5856e6f745597650bc7434cc717))
* use ResultPath for verifier output instead of OutputPath ([e6201a6](https://github.com/fundapps/github-workflows/commit/e6201a601daee832da816df310b9805c2f328527))
* use ResultPath for verifier output instead of OutputPath ([19fb2b7](https://github.com/fundapps/github-workflows/commit/19fb2b7a73559a215f29dc6a0b4b98e620b766a8))
* use ResultPath for verifier output instead of OutputPath ([2365990](https://github.com/fundapps/github-workflows/commit/2365990a2fb754665de0b7a07690b44546b5f650))
* use ResultPath for verifier output instead of OutputPath ([b0cb9e1](https://github.com/fundapps/github-workflows/commit/b0cb9e105575fc743ffe0575ff1117d6b550e438))
* use ResultPath for verifier output instead of OutputPath ([7b7e0f5](https://github.com/fundapps/github-workflows/commit/7b7e0f5aa5b04733ac9d4f03ecce39d1802a39f1))
* use ResultPath for verifier output instead of OutputPath ([a70bdc3](https://github.com/fundapps/github-workflows/commit/a70bdc3344819d963978d5c11e1ea3101d21f925))
* yor workflow unable get version ([332ac52](https://github.com/fundapps/github-workflows/commit/332ac522e4f7012f74a0a0b124097b7aae773512))
