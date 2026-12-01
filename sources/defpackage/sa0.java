package defpackage;

import android.view.animation.PathInterpolator;
import androidx.lifecycle.LiveDataScope;
import androidx.slidingpanelayout.widget.SlidingPaneLayout;
import androidx.transition.ChangeBounds;
import androidx.transition.TransitionManager;
import androidx.window.layout.FoldingFeature;
import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sa0 implements FlowCollector {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ sa0(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // kotlinx.coroutines.flow.FlowCollector
    public final Object emit(Object obj, Continuation continuation) {
        w82 w82Var;
        byte b = this.a;
        Object obj2 = this.b;
        switch (b) {
            case 0:
                ((oj1) obj2).element = obj;
                throw new a(this);
            case 1:
                Object objEmit = ((LiveDataScope) obj2).emit(obj, continuation);
                return objEmit == qt.COROUTINE_SUSPENDED ? objEmit : w82.INSTANCE;
            default:
                FoldingFeature foldingFeature = (FoldingFeature) obj;
                k11 k11Var = ((eb0) obj2).d;
                if (k11Var == null) {
                    w82Var = null;
                } else {
                    SlidingPaneLayout slidingPaneLayout = (SlidingPaneLayout) k11Var.b;
                    slidingPaneLayout.v = foldingFeature;
                    ChangeBounds changeBounds = new ChangeBounds();
                    changeBounds.setDuration(300L);
                    changeBounds.setInterpolator(new PathInterpolator(0.2f, qf.HUE_RED, qf.HUE_RED, 1.0f));
                    TransitionManager.beginDelayedTransition(slidingPaneLayout, changeBounds);
                    slidingPaneLayout.requestLayout();
                    w82Var = w82.INSTANCE;
                }
                return w82Var == qt.COROUTINE_SUSPENDED ? w82Var : w82.INSTANCE;
        }
    }
}
