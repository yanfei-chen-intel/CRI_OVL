# Test Plan

## Module Details
Module Name: <b>SIO_BSCAN</b><br>
Owner: <b>Adam Watson</b>

## Module Purpose And Strategy
1. What is this module intended?

Boundary scan testing for IO buffers including:

	- Chain test
	- Pulse TX
	- Train TX
	- Pulse Loopback
	- Train Loopback


1. Per-Subflow top-level diagram.

```mermaid
flowchart LR
	subgraph END
	Min --> Nom --> Max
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
    - PrimePatConfigTestMethod (?)
    - PrimeFunctionalTestMethod

1.	What user functions uses this module?

    - None

1.	What is the binning strategy?

    - Bin 25

1.	What TP-knobs are the module using?
	- [ ] Yes
	- [X] No

## PreSi Module Validation
1.	Define your Offline validation plans

    - TBD

## Recovery Plan
1. Which IPs are tested by the Module?
    - All IOs with BSCAN support

|IP|Is Recoverable?|Module Suport Recovery|If recoverable and not supported, why?|
|:-|:-:|:-:|:-|
|NA|No|No|NA|

