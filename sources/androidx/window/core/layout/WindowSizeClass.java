package androidx.window.core.layout;

import defpackage.ap;
import defpackage.qf;
import defpackage.uo;
import defpackage.vo;
import defpackage.wo;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WindowSizeClass {
    public static final Set<WindowSizeClass> BREAKPOINTS_V1;
    public static final Companion Companion = new Companion(0);
    public static final int HEIGHT_DP_EXPANDED_LOWER_BOUND = 900;
    public static final int HEIGHT_DP_MEDIUM_LOWER_BOUND = 480;
    public static final int WIDTH_DP_EXPANDED_LOWER_BOUND = 840;
    public static final int WIDTH_DP_MEDIUM_LOWER_BOUND = 600;
    public static final List c;
    public static final List d;
    public final int a;
    public final int b;

    static {
        List listI = vo.i(0, 600, Integer.valueOf(WIDTH_DP_EXPANDED_LOWER_BOUND));
        c = listI;
        d = vo.i(0, Integer.valueOf(HEIGHT_DP_MEDIUM_LOWER_BOUND), 900);
        ArrayList arrayList = new ArrayList();
        Iterator it = listI.iterator();
        while (it.hasNext()) {
            int iIntValue = ((Number) it.next()).intValue();
            List list = d;
            ArrayList arrayList2 = new ArrayList(wo.z(list, 10));
            Iterator it2 = list.iterator();
            while (it2.hasNext()) {
                arrayList2.add(new WindowSizeClass(iIntValue, ((Number) it2.next()).intValue()));
            }
            ap.A(arrayList2, arrayList);
        }
        BREAKPOINTS_V1 = uo.a0(arrayList);
    }

    public WindowSizeClass(int i, int i2) {
        this.a = i;
        this.b = i2;
        if (i < 0) {
            throw new IllegalArgumentException(("Expected minWidthDp to be at least 0, minWidthDp: " + i + '.').toString());
        }
        if (i2 >= 0) {
            return;
        }
        throw new IllegalArgumentException(("Expected minHeightDp to be at least 0, minHeightDp: " + i2 + '.').toString());
    }

    public static final WindowSizeClass compute(float f, float f2) {
        return Companion.compute(f, f2);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || WindowSizeClass.class != obj.getClass()) {
            return false;
        }
        WindowSizeClass windowSizeClass = (WindowSizeClass) obj;
        return this.a == windowSizeClass.a && this.b == windowSizeClass.b;
    }

    public final int getMinHeightDp() {
        return this.b;
    }

    public final int getMinWidthDp() {
        return this.a;
    }

    public final WindowHeightSizeClass getWindowHeightSizeClass() {
        WindowHeightSizeClass.Companion companion = WindowHeightSizeClass.Companion;
        float f = this.b;
        companion.getClass();
        if (f >= qf.HUE_RED) {
            if (f < 480.0f) {
                return WindowHeightSizeClass.COMPACT;
            }
            return f < 900.0f ? WindowHeightSizeClass.MEDIUM : WindowHeightSizeClass.EXPANDED;
        }
        throw new IllegalArgumentException(("Height must be positive, received " + f).toString());
    }

    public final WindowWidthSizeClass getWindowWidthSizeClass() {
        WindowWidthSizeClass.Companion companion = WindowWidthSizeClass.Companion;
        float f = this.a;
        companion.getClass();
        if (f >= qf.HUE_RED) {
            if (f < 600.0f) {
                return WindowWidthSizeClass.COMPACT;
            }
            return f < 840.0f ? WindowWidthSizeClass.MEDIUM : WindowWidthSizeClass.EXPANDED;
        }
        throw new IllegalArgumentException(("Width must be positive, received " + f).toString());
    }

    public final int hashCode() {
        return (this.a * 31) + this.b;
    }

    public final boolean isAtLeastBreakpoint(int i, int i2) {
        return isWidthAtLeastBreakpoint(i) && isHeightAtLeastBreakpoint(i2);
    }

    public final boolean isHeightAtLeastBreakpoint(int i) {
        return this.b >= i;
    }

    public final boolean isWidthAtLeastBreakpoint(int i) {
        return this.a >= i;
    }

    public final String toString() {
        return "WindowSizeClass(minWidthDp=" + this.a + ", minHeightDp=" + this.b + ')';
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final WindowSizeClass compute(float f, float f2) {
            int i;
            int i2 = 0;
            if (f >= 840.0f) {
                i = WindowSizeClass.WIDTH_DP_EXPANDED_LOWER_BOUND;
            } else {
                i = f >= 600.0f ? 600 : 0;
            }
            if (f2 >= 900.0f) {
                i2 = 900;
            } else if (f2 >= 480.0f) {
                i2 = WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND;
            }
            return new WindowSizeClass(i, i2);
        }

        private Companion() {
        }
    }

    public WindowSizeClass(float f, float f2) {
        this((int) f, (int) f2);
    }
}
