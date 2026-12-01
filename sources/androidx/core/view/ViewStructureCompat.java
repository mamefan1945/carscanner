package androidx.core.view;

import android.view.ViewStructure;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ViewStructureCompat {
    public final ViewStructure a;

    public ViewStructureCompat(ViewStructure viewStructure) {
        this.a = viewStructure;
    }

    public static ViewStructureCompat toViewStructureCompat(ViewStructure viewStructure) {
        return new ViewStructureCompat(viewStructure);
    }

    public void setClassName(String str) {
        this.a.setClassName(str);
    }

    public void setContentDescription(CharSequence charSequence) {
        this.a.setContentDescription(charSequence);
    }

    public void setDimens(int i, int i2, int i3, int i4, int i5, int i6) {
        this.a.setDimens(i, i2, i3, i4, i5, i6);
    }

    public void setText(CharSequence charSequence) {
        this.a.setText(charSequence);
    }

    public ViewStructure toViewStructure() {
        return this.a;
    }
}
