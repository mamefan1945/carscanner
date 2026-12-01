package defpackage;

import android.app.Activity;
import android.graphics.Point;
import android.graphics.Rect;
import android.view.Display;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xg implements wg {
    public static final xg INSTANCE = new xg();

    @Override // defpackage.wg
    public final Rect a(Activity activity) {
        int i;
        activity.getClass();
        Display defaultDisplay = activity.getWindowManager().getDefaultDisplay();
        wz wzVar = wz.INSTANCE;
        defaultDisplay.getClass();
        wzVar.getClass();
        Point point = new Point();
        defaultDisplay.getRealSize(point);
        Rect rect = new Rect();
        int i2 = point.x;
        if (i2 == 0 || (i = point.y) == 0) {
            defaultDisplay.getRectSize(rect);
            return rect;
        }
        rect.right = i2;
        rect.bottom = i;
        return rect;
    }
}
