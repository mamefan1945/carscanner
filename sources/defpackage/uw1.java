package defpackage;

import android.view.View;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uw1 {
    public static ww1 a(View view) {
        view.getClass();
        return (view.getAlpha() == qf.HUE_RED && view.getVisibility() == 0) ? ww1.INVISIBLE : b(view.getVisibility());
    }

    public static ww1 b(int i) {
        if (i == 0) {
            return ww1.VISIBLE;
        }
        if (i == 4) {
            return ww1.INVISIBLE;
        }
        if (i == 8) {
            return ww1.GONE;
        }
        jj1.h(b2.j(i, "Unknown visibility "));
        return null;
    }
}
