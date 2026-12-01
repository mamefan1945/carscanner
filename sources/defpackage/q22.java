package defpackage;

import android.content.Context;
import android.view.View;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q22 extends tn {
    public final /* synthetic */ byte b;
    public final /* synthetic */ j22 c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ q22(Context context, int i, j22 j22Var, byte b) {
        super(context, i);
        this.b = b;
        this.c = j22Var;
    }

    @Override // defpackage.tn, androidx.core.view.AccessibilityDelegateCompat
    public final void onInitializeAccessibilityNodeInfo(View view, AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        byte b = this.b;
        j22 j22Var = this.c;
        switch (b) {
            case 0:
                super.onInitializeAccessibilityNodeInfo(view, accessibilityNodeInfoCompat);
                accessibilityNodeInfoCompat.setContentDescription(view.getResources().getString(j22Var.c == 1 ? qh1.material_hour_24h_suffix : qh1.material_hour_suffix, String.valueOf(j22Var.b())));
                break;
            default:
                super.onInitializeAccessibilityNodeInfo(view, accessibilityNodeInfoCompat);
                accessibilityNodeInfoCompat.setContentDescription(view.getResources().getString(qh1.material_minute_suffix, String.valueOf(j22Var.e)));
                break;
        }
    }
}
