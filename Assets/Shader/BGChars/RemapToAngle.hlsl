// angle_offset from 90 degrees
void RemapToAngle_float(float val, float border_left, float border_right, float angle_offset, out float angle)
{
    angle = 0;
    if (val < border_left)
        angle = angle_offset;
    else if (val < border_right)
        angle = 0;
    else
        angle = -angle_offset;
}