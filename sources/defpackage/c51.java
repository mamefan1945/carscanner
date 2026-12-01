package defpackage;

import android.view.View;
import androidx.core.view.AccessibilityDelegateCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c51 extends AccessibilityDelegateCompat {
    public final /* synthetic */ int a;
    public final /* synthetic */ boolean b;
    public final /* synthetic */ d51 c;

    public c51(d51 d51Var, int i, boolean z) {
        this.c = d51Var;
        this.a = i;
        this.b = z;
    }

    @Override // androidx.core.view.AccessibilityDelegateCompat
    public final void onInitializeAccessibilityNodeInfo(View view, AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        super.onInitializeAccessibilityNodeInfo(view, accessibilityNodeInfoCompat);
        l51 l51Var = this.c.d;
        int i = this.a;
        int i2 = i;
        for (int i3 = 0; i3 < i; i3++) {
            if (l51Var.f.getItemViewType(i3) == 2 || l51Var.f.getItemViewType(i3) == 3) {
                i2--;
            }
        }
        accessibilityNodeInfoCompat.setCollectionItemInfo(AccessibilityNodeInfoCompat.CollectionItemInfoCompat.obtain(i2, 1, 1, 1, this.b, view.isSelected()));
    }
}
