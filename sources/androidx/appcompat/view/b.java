package androidx.appcompat.view;

import android.content.Context;
import android.view.Menu;
import android.view.MenuItem;
import androidx.core.internal.view.SupportMenuItem;
import defpackage.g01;
import defpackage.mz1;
import defpackage.oz1;
import defpackage.qv1;
import defpackage.yz0;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b implements ActionMode.Callback {
    public final android.view.ActionMode.Callback a;
    public final Context b;
    public final ArrayList c = new ArrayList();
    public final qv1 d = new qv1(0);

    public b(Context context, android.view.ActionMode.Callback callback) {
        this.b = context;
        this.a = callback;
    }

    public final mz1 a(ActionMode actionMode) {
        ArrayList arrayList = this.c;
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            mz1 mz1Var = (mz1) arrayList.get(i);
            if (mz1Var != null && mz1Var.b == actionMode) {
                return mz1Var;
            }
        }
        mz1 mz1Var2 = new mz1(this.b, actionMode);
        arrayList.add(mz1Var2);
        return mz1Var2;
    }

    @Override // androidx.appcompat.view.ActionMode.Callback
    public final boolean onActionItemClicked(ActionMode actionMode, MenuItem menuItem) {
        return this.a.onActionItemClicked(a(actionMode), new yz0(this.b, (SupportMenuItem) menuItem));
    }

    @Override // androidx.appcompat.view.ActionMode.Callback
    public final boolean onCreateActionMode(ActionMode actionMode, Menu menu) {
        mz1 mz1VarA = a(actionMode);
        qv1 qv1Var = this.d;
        Menu g01Var = (Menu) qv1Var.get(menu);
        if (g01Var == null) {
            g01Var = new g01(this.b, (oz1) menu);
            qv1Var.put(menu, g01Var);
        }
        return this.a.onCreateActionMode(mz1VarA, g01Var);
    }

    @Override // androidx.appcompat.view.ActionMode.Callback
    public final void onDestroyActionMode(ActionMode actionMode) {
        this.a.onDestroyActionMode(a(actionMode));
    }

    @Override // androidx.appcompat.view.ActionMode.Callback
    public final boolean onPrepareActionMode(ActionMode actionMode, Menu menu) {
        mz1 mz1VarA = a(actionMode);
        qv1 qv1Var = this.d;
        Menu g01Var = (Menu) qv1Var.get(menu);
        if (g01Var == null) {
            g01Var = new g01(this.b, (oz1) menu);
            qv1Var.put(menu, g01Var);
        }
        return this.a.onPrepareActionMode(mz1VarA, g01Var);
    }
}
