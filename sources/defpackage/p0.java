package defpackage;

import android.view.accessibility.AccessibilityManager;
import android.widget.AutoCompleteTextView;
import androidx.core.view.ViewCompat;
import com.google.android.material.search.SearchBar;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p0 implements AccessibilityManager.TouchExplorationStateChangeListener {
    public final o2 a;

    public p0(o2 o2Var) {
        this.a = o2Var;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof p0) {
            return this.a.equals(((p0) obj).a);
        }
        return false;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    @Override // android.view.accessibility.AccessibilityManager.TouchExplorationStateChangeListener
    public final void onTouchExplorationStateChanged(boolean z) {
        o2 o2Var = this.a;
        byte b = o2Var.a;
        Object obj = o2Var.b;
        switch (b) {
            case 8:
                o10 o10Var = (o10) obj;
                AutoCompleteTextView autoCompleteTextView = o10Var.h;
                if (autoCompleteTextView != null && autoCompleteTextView.getInputType() == 0) {
                    ViewCompat.setImportantForAccessibility(o10Var.d, z ? 2 : 1);
                    break;
                }
                break;
            default:
                int i = SearchBar.m0;
                ((SearchBar) obj).setFocusableInTouchMode(z);
                break;
        }
    }
}
