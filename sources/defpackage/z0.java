package defpackage;

import android.app.Notification;
import android.view.View;
import android.view.accessibility.AccessibilityNodeInfo;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class z0 {
    public static void a(AccessibilityNodeInfo accessibilityNodeInfo, View view, int i) {
        accessibilityNodeInfo.addLabeledBy(view, i);
    }

    public static int b(AccessibilityNodeInfo accessibilityNodeInfo) {
        return accessibilityNodeInfo.getChecked();
    }

    public static int c(AccessibilityNodeInfo accessibilityNodeInfo) {
        return accessibilityNodeInfo.getExpandedState();
    }

    public static ArrayList d(AccessibilityNodeInfo accessibilityNodeInfo) {
        List<AccessibilityNodeInfo> labeledByList = accessibilityNodeInfo.getLabeledByList();
        ArrayList arrayList = new ArrayList(labeledByList.size());
        for (AccessibilityNodeInfo accessibilityNodeInfo2 : labeledByList) {
            if (accessibilityNodeInfo2 != null) {
                arrayList.add(AccessibilityNodeInfoCompat.wrap(accessibilityNodeInfo2));
            }
        }
        return arrayList;
    }

    public static CharSequence e(AccessibilityNodeInfo accessibilityNodeInfo) {
        return accessibilityNodeInfo.getSupplementalDescription();
    }

    public static boolean f(Notification notification) {
        return notification.hasPromotableCharacteristics();
    }

    public static boolean g(AccessibilityNodeInfo accessibilityNodeInfo) {
        return accessibilityNodeInfo.isFieldRequired();
    }

    public static boolean h(AccessibilityNodeInfo accessibilityNodeInfo, View view, int i) {
        return accessibilityNodeInfo.removeLabeledBy(view, i);
    }

    public static void i(AccessibilityNodeInfo accessibilityNodeInfo, int i) {
        accessibilityNodeInfo.setChecked(i);
    }

    public static void j(AccessibilityNodeInfo accessibilityNodeInfo, int i) {
        accessibilityNodeInfo.setExpandedState(i);
    }

    public static void k(AccessibilityNodeInfo accessibilityNodeInfo, boolean z) {
        accessibilityNodeInfo.setFieldRequired(z);
    }

    public static void l(Notification.Builder builder, String str) {
        builder.setShortCriticalText(str);
    }

    public static void m(AccessibilityNodeInfo accessibilityNodeInfo, CharSequence charSequence) {
        accessibilityNodeInfo.setSupplementalDescription(charSequence);
    }
}
