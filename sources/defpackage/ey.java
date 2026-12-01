package defpackage;

import android.content.Context;
import android.content.res.Configuration;
import android.view.WindowMetrics;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ey implements cy {
    public static final ey INSTANCE = new ey();

    @Override // defpackage.cy
    public final float a(Configuration configuration, WindowMetrics windowMetrics) {
        return configuration.densityDpi / 160.0f;
    }

    @Override // defpackage.cy
    public final float b(Context context) {
        return context.getResources().getDisplayMetrics().density;
    }
}
