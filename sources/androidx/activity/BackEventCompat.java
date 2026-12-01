package androidx.activity;

import android.os.Build;
import android.window.BackEvent;
import androidx.navigationevent.NavigationEvent;
import defpackage.qw;
import defpackage.vd;
import defpackage.wd;
import defpackage.y2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class BackEventCompat {
    public static final wd Companion = new wd();
    public static final int EDGE_LEFT = 0;
    public static final int EDGE_NONE = 2;
    public static final int EDGE_RIGHT = 1;
    public final float a;
    public final float b;
    public final float c;
    public final int d;
    public final long e;

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public BackEventCompat(BackEvent backEvent) {
        this(backEvent.getTouchX(), backEvent.getTouchY(), backEvent.getProgress(), backEvent.getSwipeEdge(), Build.VERSION.SDK_INT >= 36 ? backEvent.getFrameTimeMillis() : 0L);
        backEvent.getClass();
    }

    public final long getFrameTimeMillis() {
        return this.e;
    }

    public final float getProgress() {
        return this.c;
    }

    public final int getSwipeEdge() {
        return this.d;
    }

    public final float getTouchX() {
        return this.a;
    }

    public final float getTouchY() {
        return this.b;
    }

    public final BackEvent toBackEvent() {
        if (Build.VERSION.SDK_INT >= 36) {
            y2.j();
            return vd.d(this.a, this.b, this.c, this.d, this.e);
        }
        y2.j();
        return y2.i(this.a, this.b, this.c, this.d);
    }

    public final NavigationEvent toNavigationEvent() {
        return new NavigationEvent(this.d, this.c, this.a, this.b, this.e);
    }

    public final String toString() {
        return "BackEventCompat(touchX=" + this.a + ", touchY=" + this.b + ", progress=" + this.c + ", swipeEdge=" + this.d + ", frameTimeMillis=" + this.e + ')';
    }

    public BackEventCompat(float f, float f2, float f3, int i, long j) {
        this.a = f;
        this.b = f2;
        this.c = f3;
        this.d = i;
        this.e = j;
    }

    public /* synthetic */ BackEventCompat(float f, float f2, float f3, int i, long j, int i2, qw qwVar) {
        this(f, f2, f3, i, (i2 & 16) != 0 ? 0L : j);
    }

    public BackEventCompat(float f, float f2, float f3, int i) {
        this(f, f2, f3, i, 0L, 16, null);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public BackEventCompat(NavigationEvent navigationEvent) {
        this(navigationEvent.getTouchX(), navigationEvent.getTouchY(), navigationEvent.getProgress(), navigationEvent.getSwipeEdge(), navigationEvent.getFrameTimeMillis());
        navigationEvent.getClass();
    }
}
