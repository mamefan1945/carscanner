package defpackage;

import com.google.android.material.datepicker.CalendarConstraints;
import com.google.android.material.datepicker.OnSelectionChangedListener;
import com.google.android.material.datepicker.f;
import com.google.android.material.textfield.TextInputLayout;
import java.text.SimpleDateFormat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rv1 extends f {
    public final /* synthetic */ OnSelectionChangedListener i;
    public final /* synthetic */ TextInputLayout j;
    public final /* synthetic */ sv1 k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public rv1(sv1 sv1Var, String str, SimpleDateFormat simpleDateFormat, TextInputLayout textInputLayout, CalendarConstraints calendarConstraints, OnSelectionChangedListener onSelectionChangedListener, TextInputLayout textInputLayout2) {
        super(str, simpleDateFormat, textInputLayout, calendarConstraints);
        this.k = sv1Var;
        this.i = onSelectionChangedListener;
        this.j = textInputLayout2;
    }

    @Override // com.google.android.material.datepicker.f
    public final void a() {
        this.k.a = this.j.getError();
        this.i.onIncompleteSelectionChanged();
    }

    @Override // com.google.android.material.datepicker.f
    public final void b(Long l) {
        sv1 sv1Var = this.k;
        if (l == null) {
            sv1Var.b = null;
            l = null;
        } else {
            sv1Var.b = l;
        }
        sv1Var.a = null;
        this.i.a(l);
    }
}
