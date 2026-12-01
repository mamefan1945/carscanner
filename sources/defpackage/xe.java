package defpackage;

import android.animation.ValueAnimator;
import android.view.View;
import android.widget.TextView;
import androidx.core.view.ViewCompat;
import androidx.recyclerview.widget.n;
import com.google.android.material.appbar.CollapsingToolbarLayout;
import com.google.android.material.bottomsheet.BottomSheetBehavior;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.android.material.tabs.TabLayout;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xe implements ValueAnimator.AnimatorUpdateListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ xe(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.animation.ValueAnimator.AnimatorUpdateListener
    public final void onAnimationUpdate(ValueAnimator valueAnimator) {
        byte b = this.a;
        int i = 0;
        Object obj = this.b;
        switch (b) {
            case 0:
                float fFloatValue = ((Float) valueAnimator.getAnimatedValue()).floatValue();
                ef efVar = (ef) obj;
                ArrayList arrayList = efVar.l;
                int size = arrayList.size();
                while (i < size) {
                    Object obj2 = arrayList.get(i);
                    i++;
                    y32 y32Var = (y32) obj2;
                    y32Var.N = 1.2f;
                    y32Var.L = fFloatValue;
                    y32Var.M = fFloatValue;
                    y32Var.O = k7.b(qf.HUE_RED, 1.0f, 0.19f, 1.0f, fFloatValue);
                    y32Var.invalidateSelf();
                }
                ViewCompat.postInvalidateOnAnimation(efVar);
                break;
            case 1:
                float fFloatValue2 = ((Float) valueAnimator.getAnimatedValue()).floatValue();
                MaterialShapeDrawable materialShapeDrawable = ((BottomSheetBehavior) obj).j;
                if (materialShapeDrawable != null) {
                    materialShapeDrawable.setInterpolation(fFloatValue2);
                }
                break;
            case 2:
                ((CollapsingToolbarLayout) obj).setScrimAlpha(((Integer) valueAnimator.getAnimatedValue()).intValue());
                break;
            case 3:
                ((View) obj).invalidate();
                break;
            case 4:
                int iFloatValue = (int) (((Float) valueAnimator.getAnimatedValue()).floatValue() * 255.0f);
                n nVar = (n) obj;
                nVar.c.setAlpha(iFloatValue);
                nVar.d.setAlpha(iFloatValue);
                nVar.s.invalidate();
                break;
            case 5:
                ((TabLayout) obj).scrollTo(((Integer) valueAnimator.getAnimatedValue()).intValue(), 0);
                break;
            default:
                float fFloatValue3 = ((Float) valueAnimator.getAnimatedValue()).floatValue();
                TextView textView = (TextView) obj;
                textView.setScaleX(fFloatValue3);
                textView.setScaleY(fFloatValue3);
                break;
        }
    }
}
