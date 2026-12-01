package defpackage;

import android.os.Bundle;
import android.view.View;
import android.view.accessibility.AccessibilityManager;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.core.view.accessibility.AccessibilityNodeProviderCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p70 extends AccessibilityNodeProviderCompat {
    public final /* synthetic */ q70 a;

    public p70(q70 q70Var) {
        this.a = q70Var;
    }

    @Override // androidx.core.view.accessibility.AccessibilityNodeProviderCompat
    public final AccessibilityNodeInfoCompat createAccessibilityNodeInfo(int i) {
        return AccessibilityNodeInfoCompat.obtain(this.a.i(i));
    }

    @Override // androidx.core.view.accessibility.AccessibilityNodeProviderCompat
    public final AccessibilityNodeInfoCompat findFocus(int i) {
        q70 q70Var = this.a;
        int i2 = i == 2 ? q70Var.h : q70Var.i;
        if (i2 == Integer.MIN_VALUE) {
            return null;
        }
        return createAccessibilityNodeInfo(i2);
    }

    @Override // androidx.core.view.accessibility.AccessibilityNodeProviderCompat
    public final boolean performAction(int i, int i2, Bundle bundle) {
        int i3;
        q70 q70Var = this.a;
        View view = q70Var.f;
        if (i == -1) {
            return view.performAccessibilityAction(i2, bundle);
        }
        if (i2 == 1) {
            return q70Var.n(i);
        }
        if (i2 == 2) {
            return q70Var.a(i);
        }
        if (i2 != 64) {
            if (i2 != 128) {
                return q70Var.j(i, i2, bundle);
            }
            if (q70Var.h != i) {
                return false;
            }
            q70Var.h = Integer.MIN_VALUE;
            view.invalidate();
            q70Var.o(i, 65536);
            return true;
        }
        AccessibilityManager accessibilityManager = q70Var.e;
        if (!accessibilityManager.isEnabled() || !accessibilityManager.isTouchExplorationEnabled() || (i3 = q70Var.h) == i) {
            return false;
        }
        if (i3 != Integer.MIN_VALUE) {
            q70Var.h = Integer.MIN_VALUE;
            view.invalidate();
            q70Var.o(i3, 65536);
        }
        q70Var.h = i;
        view.invalidate();
        q70Var.o(i, AccessibilityNodeInfoCompat.ACTION_PASTE);
        return true;
    }
}
