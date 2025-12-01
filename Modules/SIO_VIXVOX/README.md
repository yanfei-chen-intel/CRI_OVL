# Test Plan

## Module Details
Module Name: <b>SIO_VIXVOX</b><br>
Owner: <b>Adam Watson</b>

## Module Purpose And Strategy
1. What is this module intended?

Testing IO VIX and VOX

1. Per-Subflow top-level diagram.

```mermaid
flowchart LR
    Upstream-->END
	subgraph END[END Subflow]
	subgraph SIO_VIXVOX
    subgraph VIX
	MIN[min] --> NOM[nom] --> MAX[max]
	end
    
	subgraph VOX
	MIN1[min] --> NOM1[nom] --> MAX1[max]
	end
	VIX --> VOX
	end
    end
	END --> FINAL[FINAL Subflow]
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

    - Bin 13

1.	What TP-knobs are the module using?
	- [ ] Yes
	- [X] No

## PreSi Module Validation
1.	Define your Offline validation plans

    - TBD

## Recovery Plan
1. Which IPs are tested by the Module?
    - VIX / VOX

|IP|Is Recoverable?|Module Suport Recovery|If recoverable and not supported, why?|
|:-|:-:|:-:|:-|
|NA|No|No|NA|

