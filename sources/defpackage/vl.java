package defpackage;

import android.view.View;
import android.view.ViewGroup;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vl {
    public final HashMap a = new HashMap();
    public final HashSet b = new HashSet();
    public jm c;
    public boolean d;
    public boolean e;

    public final boolean a(hx0 hx0Var) {
        int id = hx0Var.getId();
        Integer numValueOf = Integer.valueOf(id);
        HashSet hashSet = this.b;
        if (hashSet.contains(numValueOf)) {
            return false;
        }
        hx0 hx0Var2 = (hx0) this.a.get(Integer.valueOf(c()));
        if (hx0Var2 != null) {
            e(hx0Var2, false);
        }
        boolean zAdd = hashSet.add(Integer.valueOf(id));
        if (!hx0Var.isChecked()) {
            hx0Var.setChecked(true);
        }
        return zAdd;
    }

    public final ArrayList b(ViewGroup viewGroup) {
        HashSet hashSet = new HashSet(this.b);
        ArrayList arrayList = new ArrayList();
        for (int i = 0; i < viewGroup.getChildCount(); i++) {
            View childAt = viewGroup.getChildAt(i);
            if ((childAt instanceof hx0) && hashSet.contains(Integer.valueOf(childAt.getId()))) {
                arrayList.add(Integer.valueOf(childAt.getId()));
            }
        }
        return arrayList;
    }

    public final int c() {
        if (!this.d) {
            return -1;
        }
        HashSet hashSet = this.b;
        if (hashSet.isEmpty()) {
            return -1;
        }
        return ((Integer) hashSet.iterator().next()).intValue();
    }

    public final void d() {
        jm jmVar = this.c;
        if (jmVar != null) {
            new HashSet(this.b);
            om omVar = jmVar.a;
            mm mmVar = omVar.g;
            if (mmVar != null) {
                omVar.h.b(omVar);
                om omVar2 = ((jm) mmVar).a;
                if (omVar2.h.d) {
                    omVar2.getCheckedChipId();
                    throw null;
                }
            }
        }
    }

    public final boolean e(hx0 hx0Var, boolean z) {
        int id = hx0Var.getId();
        Integer numValueOf = Integer.valueOf(id);
        HashSet hashSet = this.b;
        if (!hashSet.contains(numValueOf)) {
            return false;
        }
        if (z && hashSet.size() == 1 && hashSet.contains(Integer.valueOf(id))) {
            hx0Var.setChecked(true);
            return false;
        }
        boolean zRemove = hashSet.remove(Integer.valueOf(id));
        if (hx0Var.isChecked()) {
            hx0Var.setChecked(false);
        }
        return zRemove;
    }
}
