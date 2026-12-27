# Water level indicator

Four-level water detector built from logic ICs, with no microcontroller. Team project by four students for the digital logic design lab.

Parts: 74HC04 hex inverter, ULN2003A Darlington driver, four wire probes, three LEDs, a buzzer, a 9V battery.

| Level | S1-S4 | Green | Yellow | Red | Buzzer |
|---|---|---|---|---|---|
| Empty | 0000 | off | off | off | off |
| Low | 1000 | on | off | off | off |
| Medium | 1100 | off | on | off | off |
| High | 1110 | off | off | on | off |
| Full | 1111 | off | off | on | on |

![Circuit](circuit.jpg)
![Block diagram](block-diagram.jpg)
![Flowchart](flowchart.jpg)
