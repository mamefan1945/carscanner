package defpackage;

import android.os.SystemClock;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewParent;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fc0 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ gc0 b;

    public /* synthetic */ fc0(gc0 gc0Var, byte b) {
        this.a = b;
        this.b = gc0Var;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        gc0 gc0Var = this.b;
        switch (b) {
            case 0:
                ViewParent parent = gc0Var.d.getParent();
                if (parent != null) {
                    parent.requestDisallowInterceptTouchEvent(true);
                }
                break;
            default:
                gc0Var.a();
                View view = gc0Var.d;
                if (view.isEnabled() && !view.isLongClickable() && gc0Var.c()) {
                    view.getParent().requestDisallowInterceptTouchEvent(true);
                    long jUptimeMillis = SystemClock.uptimeMillis();
                    MotionEvent motionEventObtain = MotionEvent.obtain(jUptimeMillis, jUptimeMillis, 3, qf.HUE_RED, qf.HUE_RED, 0);
                    view.onTouchEvent(motionEventObtain);
                    motionEventObtain.recycle();
                    gc0Var.g = true;
                    break;
                }
                break;
        }
    }
}
