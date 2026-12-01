package defpackage;

import androidx.constraintlayout.motion.widget.MotionLayout;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r11 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ MotionLayout b;

    public /* synthetic */ r11(MotionLayout motionLayout, byte b) {
        this.a = b;
        this.b = motionLayout;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        MotionLayout motionLayout = this.b;
        switch (b) {
            case 0:
                motionLayout.u0.a();
                break;
            case 1:
                motionLayout.y0 = false;
                break;
            default:
                motionLayout.u0.a();
                break;
        }
    }
}
