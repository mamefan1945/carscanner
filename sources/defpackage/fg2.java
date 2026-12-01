package defpackage;

import android.app.Activity;
import android.content.Context;
import android.content.ContextWrapper;
import android.graphics.Point;
import android.graphics.Rect;
import android.inputmethodservice.InputMethodService;
import android.view.Display;
import android.view.WindowManager;
import androidx.window.layout.WindowMetrics;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fg2 implements cg2 {
    public static final fg2 INSTANCE = new fg2();

    @Override // defpackage.cg2
    public final WindowMetrics a(Activity activity, cy cyVar) {
        activity.getClass();
        wg.Companion.getClass();
        return new WindowMetrics(new ug(vg.a().a(activity)), cyVar.b(activity));
    }

    @Override // defpackage.cg2
    public final WindowMetrics b(android.view.WindowMetrics windowMetrics, float f) {
        throw new UnsupportedOperationException("translateWindowMetrics not available before API30");
    }

    @Override // defpackage.cg2
    public final WindowMetrics c(Context context, cy cyVar) {
        boolean z;
        os.INSTANCE.getClass();
        Context baseContext = context;
        while (true) {
            if (!(baseContext instanceof ContextWrapper)) {
                jj1.g(context, "Context ", " is not a UiContext");
                return null;
            }
            z = baseContext instanceof Activity;
            if (z || (baseContext instanceof InputMethodService)) {
                break;
            }
            ContextWrapper contextWrapper = (ContextWrapper) baseContext;
            if (contextWrapper.getBaseContext() == null) {
                break;
            }
            baseContext = contextWrapper.getBaseContext();
            baseContext.getClass();
        }
        if (z) {
            return a((Activity) baseContext, cyVar);
        }
        if (!(baseContext instanceof InputMethodService)) {
            throw new IllegalArgumentException(context + " is not a UiContext");
        }
        Object systemService = context.getSystemService("window");
        systemService.getClass();
        wz wzVar = wz.INSTANCE;
        Display defaultDisplay = ((WindowManager) systemService).getDefaultDisplay();
        defaultDisplay.getClass();
        wzVar.getClass();
        Point point = new Point();
        defaultDisplay.getRealSize(point);
        return new WindowMetrics(new Rect(0, 0, point.x, point.y), cyVar.b(context));
    }
}
