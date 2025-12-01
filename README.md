[![Pull Request](https://github.com/intel-restricted/applications.manufacturing.ate-test.torch.graphics.bmg.sort.bmg-g21/actions/workflows/pull_request.yml/badge.svg)](https://github.com/intel-restricted/applications.manufacturing.ate-test.torch.graphics.bmg.sort.bmg-g21/actions/workflows/pull_request.yml)
[![Clean Up](https://github.com/intel-restricted/applications.manufacturing.ate-test.torch.graphics.bmg.sort.bmg-g21/actions/workflows/cleanup.yml/badge.svg)](https://github.com/intel-restricted/applications.manufacturing.ate-test.torch.graphics.bmg.sort.bmg-g21/actions/workflows/cleanup.yml)

# BMG Sort Test Program (BMG G21)
***Torch Sort Test program for BMG for both Hot and Cold temperatures.***

# Test Program Change
## Workflow
BMG team is using native git workflow with release tags.

All Pull Request to main branch must pass Branch Protection criteria which include:
1. Github action checks which include Torch build, TRCRunner, Blankie export, Load, Init
2. Minimum number of required CODEOWNERS approval

### Notes
- Some blankie functionality may or may not work but blankie export is required for producing an HVM test program.
- Test program will accept Pull Request from anyone with access as long as the Pull request passes branch protection criteria. 
## Process
In order to make a Test Program change proposal please complete the following steps:

1. `git clone`
2. `git checkout -b your-branch-name`
3. Make your edits and commit them to `your-branch-name` and validate them
4. `git push -u origin your-branch-name`
5. Create a pull request and fill out details of why you want this change, the target branch should be `main`
6. Select `Merge when ready` on the pull request web form
7. Wait for pull request checks and approvals to complete and then your merge will complete.  If any changes are requested you will need to address first.

# Test Program Paths and Environment Setup

## I Drive mapping

 - `\\s46file1.cd.intel.com\sdx`  (Chengdu Die Sort)

## Prog and Patterns paths

 - `I:\program\1001\eng\hdmtpats\bmg\`
 - `I:\program\1001\eng\hdmtprogs\bmg_sds\`

## Permissions Information

[SDS/HDMT/SDX AGS Permissions](https://wiki.ith.intel.com/pages/viewpage.action?pageId=1150585765)

## Torch Setup

### Install Torch with Visual Studio

[Torch Install](https://dev.azure.com/mit-is/Torchwiki/_wiki/wikis/TorchWiki.wiki/687/Setup-and-Installation)

### Torch Wiki
 - https://goto.intel.com/torch
 
## Nuget Prime Setup

Visual Studio setup for Nuget packages is only required if you are doing Prime Nuget code work.

https://wiki.ith.intel.com/display/IntelTPWiki/Prime+Install+and+Setup+for+NuGet

#
### Install Nuget and Prime SPEX support in Visual Studio

[Prime extenstion instructions](https://dev.azure.com/mit-us/PrimeWiki/_wiki/wikis/PrimeWiki.wiki/28921/Install-PRIME-User-Code-Template-Extension)

The following VS vsconfig needs to be installed:
`\\amr.corp.intel.com\ec\proj\mdl\jf\intel\engineering\dev\SCI\TMM\Public\Prime\VisualStudioExtensions\VS.vsconfig`

The following need to be added to Package Sources in VS options:

 - `I:\tpapps\tmmlibs\prime\prime_v11.00.00-evg5040602-tos31000\lib\NuGets`
 - `https://pkgs.dev.azure.com/mit-us/_packaging/ATE_TestMethods/nuget/v3/index.json`
 - `\\al4file1.ra.intel.com\sdx\tpapps\tmmlibs\spex\nugets`
 - `\\amr.corp.intel.com\ec\proj\mpe\MIT_ATE_TM\NuGets`

# High Level SDS Subflow Overview

```mermaid
graph LR
A([TPI_BASE]) --> B[START]
B --> C[BEGIN]
C --> D[PREHVQK]
D --> X{Stress?}
X --> |Stress| E[STRESS]
X --> |Bypass Stress| G[END]
E --> F[POSTHVQK]
F --> G[END]
G --> H[EXVF]
H --> I[FINAL]
I --> X1{IB26?}
X1 --> |No| Y([STOP])
X1 --> |Yes - intradie retest| B[START] 
```

# What is New in BMG vs DG2

|Item|BMG|DG2|
|---|---|---|
|Process|N5|N7p|
|Assembly|Foveros|Monolithic|
|eDRAM|Supported for X3|No|
|Parallelism|Tap isolation for several networks|No|
|Reset|Pcodeless Reset|FW based Reset|
|FBIST|Yes|No|
|Pattern Gen|FLASH|VEP|

## applications.manufacturing.ate-test.torch.graphics.bmg.sort.bmg-g21
