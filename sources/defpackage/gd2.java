package defpackage;

import android.view.View;
import androidx.constraintlayout.motion.utils.ViewSpline;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gd2 extends ViewSpline {
    public final /* synthetic */ byte c;

    public /* synthetic */ gd2(byte b) {
        this.c = b;
    }

    @Override // androidx.constraintlayout.motion.utils.ViewSpline
    public final void setProperty(View view, float f) {
        switch (this.c) {
            case 0:
                view.setAlpha(get(f));
                break;
            case 1:
                view.setElevation(get(f));
                break;
            case 2:
                view.setPivotX(get(f));
                break;
            case 3:
                view.setPivotY(get(f));
                break;
            case 4:
                view.setRotation(get(f));
                break;
            case 5:
                view.setRotationX(get(f));
                break;
            case 6:
                view.setRotationY(get(f));
                break;
            case 7:
                view.setScaleX(get(f));
                break;
            case 8:
                view.setScaleY(get(f));
                break;
            case 9:
                view.setTranslationX(get(f));
                break;
            case 10:
                view.setTranslationY(get(f));
                break;
            default:
                view.setTranslationZ(get(f));
                break;
        }
    }
}
