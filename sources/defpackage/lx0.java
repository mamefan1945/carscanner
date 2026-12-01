package defpackage;

import com.google.android.material.datepicker.MaterialDatePicker;
import com.google.android.material.datepicker.OnSelectionChangedListener;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lx0 extends OnSelectionChangedListener {
    public final /* synthetic */ MaterialDatePicker a;

    public lx0(MaterialDatePicker materialDatePicker) {
        this.a = materialDatePicker;
    }

    @Override // com.google.android.material.datepicker.OnSelectionChangedListener
    public final void a(Object obj) {
        MaterialDatePicker materialDatePicker = this.a;
        String headerText = materialDatePicker.getHeaderText();
        materialDatePicker.x.setContentDescription(materialDatePicker.f().getSelectionContentDescription(materialDatePicker.requireContext()));
        materialDatePicker.x.setText(headerText);
        materialDatePicker.A.setEnabled(materialDatePicker.f().isSelectionComplete());
    }

    @Override // com.google.android.material.datepicker.OnSelectionChangedListener
    public final void onIncompleteSelectionChanged() {
        this.a.A.setEnabled(false);
    }
}
