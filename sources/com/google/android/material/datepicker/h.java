package com.google.android.material.datepicker;

import defpackage.qx0;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h extends OnSelectionChangedListener {
    public final /* synthetic */ qx0 a;

    public h(qx0 qx0Var) {
        this.a = qx0Var;
    }

    @Override // com.google.android.material.datepicker.OnSelectionChangedListener
    public final void a(Object obj) {
        Iterator<OnSelectionChangedListener<Object>> it = this.a.onSelectionChangedListeners.iterator();
        while (it.hasNext()) {
            it.next().a(obj);
        }
    }

    @Override // com.google.android.material.datepicker.OnSelectionChangedListener
    public final void onIncompleteSelectionChanged() {
        Iterator<OnSelectionChangedListener<Object>> it = this.a.onSelectionChangedListeners.iterator();
        while (it.hasNext()) {
            it.next().onIncompleteSelectionChanged();
        }
    }
}
