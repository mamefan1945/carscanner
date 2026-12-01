package defpackage;

import android.content.Context;
import android.view.WindowMetrics;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ex1 {
    public static final ex1 INSTANCE = new ex1();

    public static float a(Context context, WindowMetrics windowMetrics) {
        try {
            return windowMetrics.getDensity();
        } catch (NoSuchMethodError unused) {
            return context.getResources().getDisplayMetrics().density;
        }
    }
}
