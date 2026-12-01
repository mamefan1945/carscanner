package androidx.swiperefreshlayout.widget;

import android.view.animation.Animation;
import android.view.animation.Transformation;
import defpackage.xm;
import defpackage.ym;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d extends Animation {
    public final /* synthetic */ byte a;
    public final /* synthetic */ SwipeRefreshLayout b;

    public /* synthetic */ d(SwipeRefreshLayout swipeRefreshLayout, byte b) {
        this.a = b;
        this.b = swipeRefreshLayout;
    }

    @Override // android.view.animation.Animation
    public final void applyTransformation(float f, Transformation transformation) {
        byte b = this.a;
        SwipeRefreshLayout swipeRefreshLayout = this.b;
        switch (b) {
            case 0:
                boolean z = swipeRefreshLayout.mUsingCustomStart;
                int iAbs = swipeRefreshLayout.mSpinnerOffsetEnd;
                if (!z) {
                    iAbs -= Math.abs(swipeRefreshLayout.mOriginalOffsetTop);
                }
                int i = swipeRefreshLayout.mFrom;
                swipeRefreshLayout.setTargetOffsetTopAndBottom((i + ((int) ((iAbs - i) * f))) - swipeRefreshLayout.mCircleView.getTop());
                ym ymVar = swipeRefreshLayout.mProgress;
                float f2 = 1.0f - f;
                xm xmVar = ymVar.a;
                if (f2 != xmVar.p) {
                    xmVar.p = f2;
                }
                ymVar.invalidateSelf();
                break;
            default:
                float f3 = swipeRefreshLayout.mStartingScale;
                swipeRefreshLayout.setAnimationProgress(((-f3) * f) + f3);
                swipeRefreshLayout.moveToStart(f);
                break;
        }
    }
}
