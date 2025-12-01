# Test Plan

## Module Details
Module Name: <b>SIO_LEAKAGE</b><br>
Owner: <b>Adam Watson</b>

## Module Purpose And Strategy
1. What is this module intended?

***WIP***

1. Per-Subflow top-level diagram.

***WIP***

```mermaid
flowchart LR
	subgraph END
	BabySteps --> Loopback
	end
	END --> FINAL
```

## Module Requirement and Prerequisites 
1.	Is there any requirement before the module starts?
1.	Does this module affect other modules?
	- [ ] Yes
	- [X] No
	1. How and Why?

## Module Test Method Requirements
1.	What test methods uses this module?
    - PrimePatConfigTestMethod
    - PrimeFunctionalTestMethod

1.	What user functions uses this module?

    - None

1.	What is the binning strategy?

    - Bin 9

1.	What TP-knobs are the module using?
	- [ ] Yes
	- [X] No

## PreSi Module Validation
1.	Define your Offline validation plans

    - TBD

## Recovery Plan
1. Which IPs are tested by the Module?
    - Pin Leakage

|IP|Is Recoverable?|Module Suport Recovery|If recoverable and not supported, why?|
|:-|:-:|:-:|:-|
|NA|No|No|NA|

