package defpackage;

import androidx.constraintlayout.core.motion.utils.StopEngine;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v42 {
    public static final int ANCHOR_SIDE_BOTTOM = 3;
    public static final int ANCHOR_SIDE_END = 6;
    public static final int ANCHOR_SIDE_LEFT = 1;
    public static final int ANCHOR_SIDE_MIDDLE = 4;
    public static final int ANCHOR_SIDE_RIGHT = 2;
    public static final int ANCHOR_SIDE_START = 5;
    public static final int ANCHOR_SIDE_TOP = 0;
    public static final int BOUNDARY_BOUNCE_BOTH = 3;
    public static final int BOUNDARY_BOUNCE_END = 2;
    public static final int BOUNDARY_BOUNCE_START = 1;
    public static final int BOUNDARY_OVERSHOOT = 0;
    public static final int DRAG_ANTICLOCKWISE = 7;
    public static final int DRAG_CLOCKWISE = 6;
    public static final int DRAG_DOWN = 1;
    public static final int DRAG_END = 5;
    public static final int DRAG_LEFT = 2;
    public static final int DRAG_RIGHT = 3;
    public static final int DRAG_START = 4;
    public static final int DRAG_UP = 0;
    public static final int MODE_CONTINUOUS_VELOCITY = 0;
    public static final int MODE_SPRING = 1;
    public static final int ON_UP_AUTOCOMPLETE = 0;
    public static final int ON_UP_AUTOCOMPLETE_TO_END = 2;
    public static final int ON_UP_AUTOCOMPLETE_TO_START = 1;
    public static final int ON_UP_DECELERATE = 4;
    public static final int ON_UP_DECELERATE_AND_COMPLETE = 5;
    public static final int ON_UP_NEVER_COMPLETE_TO_END = 7;
    public static final int ON_UP_NEVER_COMPLETE_TO_START = 6;
    public static final int ON_UP_STOP = 3;
    public String a;
    public int b;
    public StopEngine c;
    public String d;
    public int e;
    public float f;
    public int g;
    public float h;
    public float i;
    public int j;
    public float k;
    public float l;
    public float m;
    public float n;
    public float o;
    public int p;
    public long q;
    public static final String[] SIDES = {"top", "left", "right", "bottom", "middle", "start", "end"};
    public static final float[][] r = {new float[]{0.5f, qf.HUE_RED}, new float[]{qf.HUE_RED, 0.5f}, new float[]{1.0f, 0.5f}, new float[]{0.5f, 1.0f}, new float[]{0.5f, 0.5f}, new float[]{qf.HUE_RED, 0.5f}, new float[]{1.0f, 0.5f}};
    public static final String[] DIRECTIONS = {"up", "down", "left", "right", "start", "end", "clockwise", "anticlockwise"};
    public static final String[] MODE = {"velocity", "spring"};
    public static final String[] TOUCH_UP = {"autocomplete", "toStart", "toEnd", "stop", "decelerate", "decelerateComplete", "neverCompleteStart", "neverCompleteEnd"};
    public static final String[] BOUNDARY = {"overshoot", "bounceStart", "bounceEnd", "bounceBoth"};
    public static final float[][] s = {new float[]{qf.HUE_RED, -1.0f}, new float[]{qf.HUE_RED, 1.0f}, new float[]{-1.0f, qf.HUE_RED}, new float[]{1.0f, qf.HUE_RED}, new float[]{-1.0f, qf.HUE_RED}, new float[]{1.0f, qf.HUE_RED}};
}
