package defpackage;

import android.view.View;
import android.view.accessibility.AccessibilityNodeInfo;
import java.util.Collections;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class a1 {
    public static AccessibilityNodeInfo.StructuredDataInfo a(AccessibilityNodeInfo accessibilityNodeInfo) {
        if (accessibilityNodeInfo == null) {
            return null;
        }
        return accessibilityNodeInfo.getStructuredDataInfo();
    }

    public static String b(AccessibilityNodeInfo.StructuredDataInfo structuredDataInfo, String str) {
        if (structuredDataInfo == null) {
            return null;
        }
        return structuredDataInfo.getAttribute(str);
    }

    public static Map c(AccessibilityNodeInfo.StructuredDataInfo structuredDataInfo) {
        return structuredDataInfo == null ? Collections.EMPTY_MAP : structuredDataInfo.getAttributes();
    }

    public static String d(AccessibilityNodeInfo.StructuredDataInfo structuredDataInfo) {
        if (structuredDataInfo == null) {
            return null;
        }
        return structuredDataInfo.getTag();
    }

    public static View e(AccessibilityNodeInfo.SelectionPosition selectionPosition) {
        return selectionPosition.getView();
    }

    public static int f(AccessibilityNodeInfo.SelectionPosition selectionPosition) {
        return selectionPosition.getVirtualDescendantId();
    }

    public static void g(AccessibilityNodeInfo.StructuredDataInfo structuredDataInfo, String str, String str2) {
        if (structuredDataInfo == null) {
            return;
        }
        structuredDataInfo.putAttribute(str, str2);
    }

    public static void h(AccessibilityNodeInfo.StructuredDataInfo structuredDataInfo, String str) {
        if (structuredDataInfo == null) {
            return;
        }
        structuredDataInfo.removeAttribute(str);
    }

    public static void i(AccessibilityNodeInfo accessibilityNodeInfo, AccessibilityNodeInfo.StructuredDataInfo structuredDataInfo) {
        if (accessibilityNodeInfo == null) {
            return;
        }
        accessibilityNodeInfo.setStructuredDataInfo(structuredDataInfo);
    }

    public static int j(AccessibilityNodeInfo.StructuredDataInfo structuredDataInfo) {
        if (structuredDataInfo == null) {
            return 0;
        }
        return structuredDataInfo.hashCode();
    }
}
