package defpackage;

import android.graphics.Rect;
import android.os.Build;
import android.view.View;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ud2 {
    public static final xd2 a;
    public static final wk b;
    public static final wk c;

    static {
        if (Build.VERSION.SDK_INT >= 29) {
            a = new yd2();
        } else {
            a = new xd2();
        }
        b = new wk(Float.class, "translationAlpha", (byte) 14);
        c = new wk(Rect.class, "clipBounds", (byte) 15);
    }

    public static void a(View view, int i, int i2, int i3, int i4) {
        a.r(view, i, i2, i3, i4);
    }

    public static void b(View view, float f) {
        a.l(view, f);
    }

    public static void c(int i, View view) {
        a.s(i, view);
    }
}
