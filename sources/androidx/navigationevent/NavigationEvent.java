package androidx.navigationevent;

import defpackage.qf;
import defpackage.qw;
import defpackage.v41;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NavigationEvent {
    public static final v41 Companion = new v41();
    public static final int EDGE_LEFT = 0;
    public static final int EDGE_NONE = 2;
    public static final int EDGE_RIGHT = 1;
    public final int a;
    public final float b;
    public final float c;
    public final float d;
    public final long e;

    public /* synthetic */ NavigationEvent(int i, float f, float f2, float f3, long j, int i2, qw qwVar) {
        this((i2 & 1) != 0 ? 2 : i, (i2 & 2) != 0 ? 0.0f : f, (i2 & 4) != 0 ? 0.0f : f2, (i2 & 8) != 0 ? 0.0f : f3, (i2 & 16) != 0 ? 0L : j);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj != null && NavigationEvent.class == obj.getClass()) {
            NavigationEvent navigationEvent = (NavigationEvent) obj;
            return this.c == navigationEvent.c && this.d == navigationEvent.d && this.b == navigationEvent.b && this.a == navigationEvent.a && this.e == navigationEvent.e;
        }
        return false;
    }

    public final long getFrameTimeMillis() {
        return this.e;
    }

    public final float getProgress() {
        return this.b;
    }

    public final int getSwipeEdge() {
        return this.a;
    }

    public final float getTouchX() {
        return this.c;
    }

    public final float getTouchY() {
        return this.d;
    }

    public final int hashCode() {
        int iFloatToIntBits = (((Float.floatToIntBits(this.b) + ((Float.floatToIntBits(this.d) + (Float.floatToIntBits(this.c) * 31)) * 31)) * 31) + this.a) * 31;
        long j = this.e;
        return iFloatToIntBits + ((int) (j ^ (j >>> 32)));
    }

    public final String toString() {
        return "NavigationEvent(touchX=" + this.c + ", touchY=" + this.d + ", progress=" + this.b + ", swipeEdge=" + this.a + ", frameTimeMillis=" + this.e + ')';
    }

    public NavigationEvent(int i) {
        this(i, qf.HUE_RED, qf.HUE_RED, qf.HUE_RED, 0L, 30, null);
    }

    public NavigationEvent(int i, float f) {
        this(i, f, qf.HUE_RED, qf.HUE_RED, 0L, 28, null);
    }

    public NavigationEvent(int i, float f, float f2) {
        this(i, f, f2, qf.HUE_RED, 0L, 24, null);
    }

    public NavigationEvent(int i, float f, float f2, float f3) {
        this(i, f, f2, f3, 0L, 16, null);
    }

    public NavigationEvent(int i, float f, float f2, float f3, long j) {
        this.a = i;
        this.b = f;
        this.c = f2;
        this.d = f3;
        this.e = j;
    }

    public NavigationEvent() {
        this(0, qf.HUE_RED, qf.HUE_RED, qf.HUE_RED, 0L, 31, null);
    }
}
