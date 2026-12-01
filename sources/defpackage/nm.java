package defpackage;

import android.view.View;
import android.view.ViewGroup;
import androidx.core.view.ViewCompat;
import com.google.android.material.chip.Chip;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nm implements ViewGroup.OnHierarchyChangeListener {
    public ViewGroup.OnHierarchyChangeListener a;
    public final /* synthetic */ om b;

    public nm(om omVar) {
        this.b = omVar;
    }

    @Override // android.view.ViewGroup.OnHierarchyChangeListener
    public final void onChildViewAdded(View view, View view2) {
        om omVar = this.b;
        if (view == omVar && (view2 instanceof Chip)) {
            if (view2.getId() == -1) {
                view2.setId(ViewCompat.generateViewId());
            }
            vl vlVar = omVar.h;
            Chip chip = (Chip) view2;
            vlVar.a.put(Integer.valueOf(chip.getId()), chip);
            if (chip.isChecked()) {
                vlVar.a(chip);
            }
            chip.setInternalOnCheckedChangeListener(new gv0((Object) vlVar, (byte) 11));
        }
        ViewGroup.OnHierarchyChangeListener onHierarchyChangeListener = this.a;
        if (onHierarchyChangeListener != null) {
            onHierarchyChangeListener.onChildViewAdded(view, view2);
        }
    }

    @Override // android.view.ViewGroup.OnHierarchyChangeListener
    public final void onChildViewRemoved(View view, View view2) {
        om omVar = this.b;
        if (view == omVar && (view2 instanceof Chip)) {
            vl vlVar = omVar.h;
            Chip chip = (Chip) view2;
            vlVar.getClass();
            chip.setInternalOnCheckedChangeListener(null);
            vlVar.a.remove(Integer.valueOf(chip.getId()));
            vlVar.b.remove(Integer.valueOf(chip.getId()));
        }
        ViewGroup.OnHierarchyChangeListener onHierarchyChangeListener = this.a;
        if (onHierarchyChangeListener != null) {
            onHierarchyChangeListener.onChildViewRemoved(view, view2);
        }
    }
}
