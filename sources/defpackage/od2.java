package defpackage;

import android.view.View;
import androidx.constraintlayout.motion.widget.MotionLayout;
import androidx.constraintlayout.motion.widget.ViewTransition;
import androidx.constraintlayout.motion.widget.ViewTransitionController;
import androidx.constraintlayout.widget.SharedValues;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class od2 implements SharedValues.SharedValuesListener {
    public final /* synthetic */ ViewTransition a;
    public final /* synthetic */ int b;
    public final /* synthetic */ boolean c;
    public final /* synthetic */ int d;
    public final /* synthetic */ ViewTransitionController e;

    public od2(ViewTransitionController viewTransitionController, ViewTransition viewTransition, int i, boolean z, int i2) {
        this.e = viewTransitionController;
        this.a = viewTransition;
        this.b = i;
        this.c = z;
        this.d = i2;
    }

    @Override // androidx.constraintlayout.widget.SharedValues.SharedValuesListener
    public final void onNewValue(int i, int i2, int i3) {
        ViewTransitionController viewTransitionController = this.e;
        MotionLayout motionLayout = viewTransitionController.a;
        ViewTransition viewTransition = this.a;
        int sharedValueCurrent = viewTransition.getSharedValueCurrent();
        viewTransition.setSharedValueCurrent(i2);
        if (this.b != i || sharedValueCurrent == i2) {
            return;
        }
        boolean z = this.c;
        int i4 = this.d;
        if (z) {
            if (i4 == i2) {
                int childCount = motionLayout.getChildCount();
                for (int i5 = 0; i5 < childCount; i5++) {
                    View childAt = motionLayout.getChildAt(i5);
                    if (viewTransition.c(childAt)) {
                        int currentState = motionLayout.getCurrentState();
                        viewTransition.a(viewTransitionController, viewTransitionController.a, currentState, motionLayout.getConstraintSet(currentState), childAt);
                    }
                }
                return;
            }
            return;
        }
        if (i4 != i2) {
            int childCount2 = motionLayout.getChildCount();
            for (int i6 = 0; i6 < childCount2; i6++) {
                View childAt2 = motionLayout.getChildAt(i6);
                if (viewTransition.c(childAt2)) {
                    int currentState2 = motionLayout.getCurrentState();
                    viewTransition.a(viewTransitionController, viewTransitionController.a, currentState2, motionLayout.getConstraintSet(currentState2), childAt2);
                }
            }
        }
    }
}
