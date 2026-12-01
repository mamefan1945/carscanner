package defpackage;

import android.app.Activity;
import android.content.Context;
import android.graphics.Rect;
import android.view.WindowManager;
import androidx.window.layout.WindowMetrics;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dg2 implements cg2 {
    public static final dg2 INSTANCE = new dg2();

    @Override // defpackage.cg2
    public final WindowMetrics a(Activity activity, cy cyVar) {
        activity.getClass();
        wg.Companion.getClass();
        return new WindowMetrics(new ug(vg.a().a(activity)), cyVar.b(activity));
    }

    @Override // defpackage.cg2
    public final WindowMetrics b(android.view.WindowMetrics windowMetrics, float f) {
        Rect bounds = windowMetrics.getBounds();
        bounds.getClass();
        return new WindowMetrics(bounds, f);
    }

    @Override // defpackage.cg2
    public final WindowMetrics c(Context context, cy cyVar) {
        WindowManager windowManager = (WindowManager) context.getSystemService(WindowManager.class);
        float f = context.getResources().getDisplayMetrics().density;
        Rect bounds = windowManager.getCurrentWindowMetrics().getBounds();
        bounds.getClass();
        return new WindowMetrics(bounds, f);
    }
}
