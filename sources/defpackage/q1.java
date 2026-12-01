package defpackage;

import android.view.View;
import androidx.appcompat.view.menu.ActionMenuItemView;
import androidx.appcompat.widget.a;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q1 extends gc0 {
    public final /* synthetic */ byte j = 0;
    public final /* synthetic */ View k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public q1(ActionMenuItemView actionMenuItemView) {
        super(actionMenuItemView);
        this.k = actionMenuItemView;
    }

    @Override // defpackage.gc0
    public final pu1 b() {
        s1 s1Var;
        byte b = this.j;
        View view = this.k;
        switch (b) {
            case 0:
                r1 r1Var = ((ActionMenuItemView) view).f;
                if (r1Var == null || (s1Var = ((t1) r1Var).a.p) == null) {
                    return null;
                }
                return s1Var.a();
            default:
                v1 v1Var = ((u1) view).a.o;
                if (v1Var == null) {
                    return null;
                }
                return v1Var.a();
        }
    }

    @Override // defpackage.gc0
    public final boolean c() {
        pu1 pu1VarB;
        byte b = this.j;
        View view = this.k;
        switch (b) {
            case 0:
                ActionMenuItemView actionMenuItemView = (ActionMenuItemView) view;
                oz0 oz0Var = actionMenuItemView.d;
                return oz0Var != null && oz0Var.invokeItem(actionMenuItemView.a) && (pu1VarB = b()) != null && pu1VarB.a();
            default:
                ((u1) view).a.n();
                return true;
        }
    }

    @Override // defpackage.gc0
    public boolean d() {
        switch (this.j) {
            case 1:
                a aVar = ((u1) this.k).a;
                if (aVar.q != null) {
                    return false;
                }
                aVar.j();
                return true;
            default:
                return super.d();
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public q1(u1 u1Var, u1 u1Var2) {
        super(u1Var2);
        this.k = u1Var;
    }
}
