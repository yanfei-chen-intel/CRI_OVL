
# Crescent Island Sort Test Program (CRI)
***Torch Sort Test program for CRI for both Hot and Cold temperatures With TOS 4.0.2.4.***

# Test Program Change
## Workflow
CRI team is using blankie workflow with release tags.

All Pull Request to main branch must pass Branch Protection criteria which include:
1. Github action checks which include Torch build, TRCRunner, Blankie export, Load, Init
2. Minimum number of required CODEOWNERS approval

### Notes
- Some blankie functionality may or may not work but blankie export is required for producing an HVM test program.
- Test program will accept Pull Request from anyone with access as long as the Pull request passes branch protection criteria. 
## Process
In order to make a Test Program change proposal please complete the following steps:

1. `git clone`
2. `blankie sync`
3. `blankie team.branch`
4. Make your edits and commit them to `your-branch-name` and validate them
5. `blankie release`
6. Create a pull request and fill out details of why you want this change, the target branch should be `TP/MAIN/CRI`
7. Select `Merge when ready` on the pull request web form
8. Wait for pull request checks and approvals to complete and then your merge will complete.  If any changes are requested you will need to address first.

# Test Program Paths and Environment Setup

## I Drive mapping

 - `\\s33file1.kssm.intel.com\sdx`  (Kulim Die Sort)

## Prog and Patterns paths

 - `I:\program\1001\eng\hdmtpats\cri_cri\`
 - `I:\program\1001\eng\hdmtprogs\cri_cri_sds\`

## Permissions Information

[SDS/HDMT/SDX AGS Permissions](https://wiki.ith.intel.com/pages/viewpage.action?pageId=1150585765)

## Torch Setup

### Install Torch with Visual Studio

[Torch Install](https://dev.azure.com/mit-is/Torchwiki/_wiki/wikis/TorchWiki.wiki/687/Setup-and-Installation)

### Torch Wiki
 - https://goto.intel.com/torch
 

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
I --> J[BIN]
J --> X1{IB26?}
X1 --> |No| Y([STOP])
X1 --> |Yes - intradie retest| B[START] 
```


## applications.manufacturing.ate-test.torch.graphics.cri.sort.cri
