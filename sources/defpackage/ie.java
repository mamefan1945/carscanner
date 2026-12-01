package defpackage;

import androidx.work.impl.constraints.ConstraintListener;
import androidx.work.impl.constraints.ConstraintsState;
import androidx.work.impl.constraints.controllers.BaseConstraintController;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ie implements ConstraintListener {
    public final /* synthetic */ BaseConstraintController a;
    public final /* synthetic */ ae1 b;

    public ie(BaseConstraintController baseConstraintController, ae1 ae1Var) {
        this.a = baseConstraintController;
        this.b = ae1Var;
    }

    @Override // androidx.work.impl.constraints.ConstraintListener
    public final void a(Object obj) {
        BaseConstraintController baseConstraintController = this.a;
        Object constraintsNotMet = baseConstraintController.isConstrained(obj) ? new ConstraintsState.ConstraintsNotMet(baseConstraintController.getReason()) : ConstraintsState.ConstraintsMet.INSTANCE;
        ae1 ae1Var = this.b;
        ae1Var.getClass();
        ae1Var.j(constraintsNotMet);
    }
}
