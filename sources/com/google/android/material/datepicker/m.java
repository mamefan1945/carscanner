package com.google.android.material.datepicker;

import androidx.fragment.app.Fragment;
import defpackage.lx0;
import java.util.LinkedHashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class m extends Fragment {
    protected final LinkedHashSet<OnSelectionChangedListener<Object>> onSelectionChangedListeners = new LinkedHashSet<>();

    public void e(lx0 lx0Var) {
        this.onSelectionChangedListeners.add(lx0Var);
    }
}
