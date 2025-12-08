<!-- CakeBaseFileStandard 1.1 -->
<!-- https://wiki.ith.intel.com/x/LrI5-w -->
<!--- TEMPLATE FOR MAPPING YOUR FIELDS FROM PULL REQUEST INTO WHITEPAPER CHANGE ITEMS AND PROGRAM RELEASE NOTES  --->
<!--- ANY LINES OUTSIDE THE WP_START AND WP_END FORMAT WILL BE IGNORED BY OUR WP TOOL.  EXAMPLE BELOW OF LINE THAT WILL BE IGNORED--->
<!--- All items with {{ Module_List }} need modules in the format of [MODULE_ABC]: for each module changed in the PR --->
Incomplete entries will be rejected during TP Integration

<!--- Example: [MODULE_ABC]: description of change (per module breakout) --->
***WP_START:Change Description***
{{Module_List}}
***WP_END***


<!--- Yield, TTG, TTB and Bin Shift are all compared to prod TP, not against ENG Kappa TPs --->
<!--- Example: [MODULE_ABC]: -0.2% (per module breakout) --->
***WP_START:Yield Change (+/- %)***
{{Module_List}}
***WP_END***


<!--- Example: [MODULE_ABC]: 2.00 (per module breakout) --->
***WP_START:TTG Change (+/- value in sec)***
{{Module_List}}
***WP_END***


<!--- Example: [MODULE_ABC]: 2.00 (per module breakout) --->
***WP_START:TTB Change (+/- value in sec)***
{{Module_List}}
***WP_END***


<!--- Example: [MODULE_ABC]: B301->B401, B4201->B4101 or No shift --->
***WP_START:Bin Shift (FBin level)***
{{Module_List}}
***WP_END***


***WP_START:Qual Document Link***

***WP_END***


***Any Other Information***

