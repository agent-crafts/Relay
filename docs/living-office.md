# Headquarters (HQ)

Approved visual direction: a virtual company operating workspace, with a premium stylized isometric office as the primary surface. The Founder receives a Chief of Staff briefing and can inspect team, meetings, work and attention context on demand. The initial preview used synthetic data; the current view reads the team directory. Future operational visualization may represent active assignments, collaboration, approvals, availability, offline desks and blockers; these are proposed visual metaphors, not approved execution rules or persisted state mappings. Premium licensed 3D assets and real orchestration remain outside the current implementation.

The owner subsequently selected a realistic corporate architectural direction over the stylized game-like look. The current scene is a procedural approximation with neutral finishes, perimeter glazing and corporate furnishings, not a photorealistic deliverable. Licensed human and furniture GLB assets and environment lighting are still required for the target quality.

## Directory-backed layout

The approved layout derives rooms from active departments and desks from active team members. Room dimensions and floor extent adapt to membership; offline members retain their desks but are not rendered as characters. The page reads the existing directory query on navigation, with no new persistence or execution integration. Room ordering follows the directory, with top-level reporting members first within each room; manager proximity, dedicated founder space, meetings, movement and live briefings remain future work. Uniform room cells simplify the initial layout; individual room sizing is not yet implemented.

Characters use a procedural 3D profile mapped to each of the 24 local avatar SVG designs, including colors, hairstyle, glasses and beard. Department labels lie flat on the exposed floor strip along the right rug edge, oriented lengthwise toward the open entrance and fixed to the room rather than the camera. Motion is a reduced-motion-aware visual illustration of persisted status, not evidence of execution. Offline characters are not rendered. The profiles approximate the illustrated avatars; exact sculpted likenesses and skinned skeletal animation are not implemented.

## Operational insights

The approved footer replaces the Team, Meetings, Work and Attention dock with Issues Raised, Tasks Completed, Decisions Made and Recommendations. The intended reporting window is since the founder's last visit; activity tracking and visit checkpoints are not implemented. Counts display zero placeholders while activity tracking is disconnected; these are not measured totals. Each card opens an explanatory placeholder rather than fictional events. The Team header control was removed; character selection and the separate Team Directory remain available. Pending Approvals remains a separate panel.

## Camera interaction

The office supports mouse orbit, right/middle-button or Shift-drag pan, wheel zoom, one-finger orbit and two-finger pan/pinch. Explicit camera buttons provide rotation, tilt, pan, zoom and reset. A stationary primary click selects a character; dragging does not. Camera elevation and zoom are bounded to keep navigation usable. All camera updates constrain the center ray to the floor footprint with a 10% perimeter inset, preventing unbounded panning away from the company. The canvas remains keyboard-focusable without a colored outline or underlined header hint. Touch gestures are captured only on the office canvas.

Camera controls are grouped in the Virtual HQ header next to fullscreen, with a collapsible menu on narrower headers. The canvas remains unobstructed.

## Desk animation

Procedural articulated upper-body, head and arm groups preserve the selected avatar profile. Working members illustrate typing and periodic mouse use; Idle and Waiting use relaxed poses and distinct head movement. Blocked and Error retain non-working poses and existing colored status labels. Offline desks remain empty. Animation respects reduced motion and pauses rendering when the document is hidden. These visual poses are status illustrations, not execution telemetry. Walking, meetings and collaboration await activity integration; licensed rigged assets are not included.

## Product naming

The navigation label is HQ, the page title is Headquarters, and the 3D scene is Virtual HQ. The preferred route is `/hq`; the existing Office controller, view paths, internal identifiers and conventional routes remain compatible.

Keyboard arrow keys pan the view continuously while the canvas has focus (click or Tab). Movement stops on key release, focus loss or visibility change; other page controls retain normal keyboard behavior.

## Team activity summary

A full-width section below the HQ workspace renders a responsive grid of active directory members, including members with Offline status. Cards display actual avatar, name, job title, department and persisted status. Completed tasks, issues, decisions and recommendations show zero placeholders; work summary and current assignment explicitly indicate disconnected tracking and execution. View activity is disabled until activity history exists. The intended reporting period is since the founder's last visit, not an implemented checkpoint or measured time range.
