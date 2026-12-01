package androidx.constraintlayout.core.state.helpers;

import androidx.constraintlayout.core.state.ConstraintReference;
import androidx.constraintlayout.core.state.HelperReference;
import androidx.constraintlayout.core.state.State;
import androidx.constraintlayout.core.widgets.Barrier;
import androidx.constraintlayout.core.widgets.HelperWidget;
import defpackage.ee;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class BarrierReference extends HelperReference {
    public State.Direction O;
    public int P;
    public Barrier Q;

    public BarrierReference(State state) {
        super(state, State.Helper.BARRIER);
    }

    @Override // androidx.constraintlayout.core.state.HelperReference, androidx.constraintlayout.core.state.ConstraintReference, androidx.constraintlayout.core.state.Reference
    public final void apply() {
        getHelperWidget();
        int i = ee.a[this.O.ordinal()];
        int i2 = 3;
        if (i == 3 || i == 4) {
            i2 = 1;
        } else if (i == 5) {
            i2 = 2;
        } else if (i != 6) {
            i2 = 0;
        }
        this.Q.setBarrierType(i2);
        this.Q.setMargin(this.P);
    }

    @Override // androidx.constraintlayout.core.state.HelperReference
    public final HelperWidget getHelperWidget() {
        Barrier barrier = this.Q;
        if (barrier != null) {
            return barrier;
        }
        Barrier barrier2 = new Barrier();
        this.Q = barrier2;
        return barrier2;
    }

    @Override // androidx.constraintlayout.core.state.ConstraintReference
    public final ConstraintReference margin(Object obj) {
        this.P = this.mHelperState.convertDimension(obj);
        return this;
    }

    public void setBarrierDirection(State.Direction direction) {
        this.O = direction;
    }

    @Override // androidx.constraintlayout.core.state.ConstraintReference
    public final ConstraintReference margin(int i) {
        this.P = i;
        return this;
    }
}
