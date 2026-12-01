package defpackage;

import android.view.View;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.recyclerview.widget.RecyclerView;
import androidx.recyclerview.widget.RecyclerViewAccessibilityDelegate;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i51 extends RecyclerViewAccessibilityDelegate {
    public final /* synthetic */ l51 c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public i51(l51 l51Var, RecyclerView recyclerView) {
        super(recyclerView);
        this.c = l51Var;
    }

    @Override // androidx.recyclerview.widget.RecyclerViewAccessibilityDelegate, androidx.core.view.AccessibilityDelegateCompat
    public final void onInitializeAccessibilityNodeInfo(View view, AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        super.onInitializeAccessibilityNodeInfo(view, accessibilityNodeInfoCompat);
        l51 l51Var = this.c.f.d;
        int i = 0;
        for (int i2 = 0; i2 < l51Var.f.a.size(); i2++) {
            int itemViewType = l51Var.f.getItemViewType(i2);
            if (itemViewType == 0 || itemViewType == 1) {
                i++;
            }
        }
        accessibilityNodeInfoCompat.setCollectionInfo(AccessibilityNodeInfoCompat.CollectionInfoCompat.obtain(i, 1, false));
    }
}
