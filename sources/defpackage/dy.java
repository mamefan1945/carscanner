package defpackage;

import android.content.Context;
import android.content.res.Configuration;
import android.view.WindowManager;
import android.view.WindowMetrics;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dy implements cy {
    public static final dy INSTANCE = new dy();

    @Override // defpackage.cy
    public final float a(Configuration configuration, WindowMetrics windowMetrics) {
        return windowMetrics.getDensity();
    }

    @Override // defpackage.cy
    public final float b(Context context) {
        return ((WindowManager) context.getSystemService(WindowManager.class)).getCurrentWindowMetrics().getDensity();
    }
}
