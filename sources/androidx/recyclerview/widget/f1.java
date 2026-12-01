package androidx.recyclerview.widget;

import defpackage.jj1;
import defpackage.nr2;
import defpackage.qv1;
import defpackage.tu0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f1 {
    public final qv1 a = new qv1(0);
    public final tu0 b = new tu0();

    public final void a(RecyclerView.ViewHolder viewHolder, RecyclerView.ItemAnimator.ItemHolderInfo itemHolderInfo) {
        qv1 qv1Var = this.a;
        d1 d1VarA = (d1) qv1Var.get(viewHolder);
        if (d1VarA == null) {
            d1VarA = d1.a();
            qv1Var.put(viewHolder, d1VarA);
        }
        d1VarA.c = itemHolderInfo;
        d1VarA.a |= 8;
    }

    public final RecyclerView.ItemAnimator.ItemHolderInfo b(RecyclerView.ViewHolder viewHolder, int i) {
        d1 d1Var;
        RecyclerView.ItemAnimator.ItemHolderInfo itemHolderInfo;
        qv1 qv1Var = this.a;
        int iD = qv1Var.d(viewHolder);
        if (iD >= 0 && (d1Var = (d1) qv1Var.h(iD)) != null) {
            int i2 = d1Var.a;
            if ((i2 & i) != 0) {
                int i3 = i2 & (~i);
                d1Var.a = i3;
                if (i == 4) {
                    itemHolderInfo = d1Var.b;
                } else if (i == 8) {
                    itemHolderInfo = d1Var.c;
                } else {
                    jj1.h("Must provide flag PRE or POST");
                }
                if ((i3 & 12) == 0) {
                    qv1Var.g(iD);
                    d1Var.a = 0;
                    d1Var.b = null;
                    d1Var.c = null;
                    d1.d.a(d1Var);
                }
                return itemHolderInfo;
            }
        }
        return null;
    }

    public final void c(RecyclerView.ViewHolder viewHolder) {
        d1 d1Var = (d1) this.a.get(viewHolder);
        if (d1Var == null) {
            return;
        }
        d1Var.a &= -2;
    }

    public final void d(RecyclerView.ViewHolder viewHolder) {
        tu0 tu0Var = this.b;
        for (int iJ = tu0Var.j() - 1; iJ >= 0; iJ--) {
            if (viewHolder == tu0Var.k(iJ)) {
                Object[] objArr = tu0Var.values;
                Object obj = objArr[iJ];
                Object obj2 = nr2.c;
                if (obj == obj2) {
                    break;
                }
                objArr[iJ] = obj2;
                tu0Var.garbage = true;
                break;
            }
        }
        d1 d1Var = (d1) this.a.remove(viewHolder);
        if (d1Var != null) {
            d1Var.a = 0;
            d1Var.b = null;
            d1Var.c = null;
            d1.d.a(d1Var);
        }
    }
}
