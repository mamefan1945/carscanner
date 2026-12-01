package com.google.android.material.datepicker;

import android.view.View;
import android.widget.AdapterView;
import androidx.recyclerview.widget.RecyclerView;
import defpackage.zw0;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j implements AdapterView.OnItemClickListener {
    public final /* synthetic */ MaterialCalendarGridView a;
    public final /* synthetic */ l b;

    public j(l lVar, MaterialCalendarGridView materialCalendarGridView) {
        this.b = lVar;
        this.a = materialCalendarGridView;
    }

    @Override // android.widget.AdapterView.OnItemClickListener
    public final void onItemClick(AdapterView adapterView, View view, int i, long j) {
        MaterialCalendarGridView materialCalendarGridView = this.a;
        i iVarA = materialCalendarGridView.a();
        if (i < iVarA.a() || i > iVarA.c()) {
            return;
        }
        g gVar = this.b.d;
        long jLongValue = materialCalendarGridView.a().getItem(i).longValue();
        zw0 zw0Var = gVar.a;
        if (zw0Var.c.getDateValidator().isValid(jLongValue)) {
            zw0Var.b.select(jLongValue);
            Iterator<OnSelectionChangedListener<Object>> it = zw0Var.onSelectionChangedListeners.iterator();
            while (it.hasNext()) {
                it.next().a(zw0Var.b.getSelection());
            }
            zw0Var.i.getAdapter().notifyDataSetChanged();
            RecyclerView recyclerView = zw0Var.h;
            if (recyclerView != null) {
                recyclerView.getAdapter().notifyDataSetChanged();
            }
        }
    }
}
