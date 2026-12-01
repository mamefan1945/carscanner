package defpackage;

import android.graphics.Rect;
import android.os.Bundle;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewParent;
import android.view.accessibility.AccessibilityEvent;
import android.view.accessibility.AccessibilityManager;
import androidx.collection.SparseArrayCompat;
import androidx.core.view.AccessibilityDelegateCompat;
import androidx.core.view.ViewCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.core.view.accessibility.AccessibilityNodeProviderCompat;
import java.util.ArrayList;
import java.util.Collections;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class q70 extends AccessibilityDelegateCompat {
    public static final int HOST_ID = -1;
    public static final int INVALID_ID = Integer.MIN_VALUE;
    public static final Rect k = new Rect(Integer.MAX_VALUE, Integer.MAX_VALUE, Integer.MIN_VALUE, Integer.MIN_VALUE);
    public static final qc l = new qc((byte) 8);
    public static final rc m = new rc((byte) 8);
    public final AccessibilityManager e;
    public final View f;
    public p70 g;
    public final Rect a = new Rect();
    public final Rect b = new Rect();
    public final Rect c = new Rect();
    public final int[] d = new int[2];
    public int h = Integer.MIN_VALUE;
    public int i = Integer.MIN_VALUE;
    public int j = Integer.MIN_VALUE;

    public q70(View view) {
        this.f = view;
        this.e = (AccessibilityManager) view.getContext().getSystemService("accessibility");
        view.setFocusable(true);
        if (view.getImportantForAccessibility() == 0) {
            view.setImportantForAccessibility(1);
        }
    }

    public final boolean a(int i) {
        if (this.i != i) {
            return false;
        }
        this.i = Integer.MIN_VALUE;
        m(i, false);
        o(i, 8);
        return true;
    }

    public final AccessibilityEvent b(int i, int i2) {
        View view = this.f;
        if (i == -1) {
            AccessibilityEvent accessibilityEventObtain = AccessibilityEvent.obtain(i2);
            view.onInitializeAccessibilityEvent(accessibilityEventObtain);
            return accessibilityEventObtain;
        }
        AccessibilityEvent accessibilityEventObtain2 = AccessibilityEvent.obtain(i2);
        AccessibilityNodeInfoCompat accessibilityNodeInfoCompatI = i(i);
        accessibilityEventObtain2.getText().add(accessibilityNodeInfoCompatI.getText());
        accessibilityEventObtain2.setContentDescription(accessibilityNodeInfoCompatI.getContentDescription());
        accessibilityEventObtain2.setScrollable(accessibilityNodeInfoCompatI.isScrollable());
        accessibilityEventObtain2.setPassword(accessibilityNodeInfoCompatI.isPassword());
        accessibilityEventObtain2.setEnabled(accessibilityNodeInfoCompatI.isEnabled());
        accessibilityEventObtain2.setChecked(accessibilityNodeInfoCompatI.isChecked());
        if (accessibilityEventObtain2.getText().isEmpty() && accessibilityEventObtain2.getContentDescription() == null) {
            t31.b("Callbacks must add text or a content description in populateEventForVirtualViewId()");
            return null;
        }
        accessibilityEventObtain2.setClassName(accessibilityNodeInfoCompatI.getClassName());
        accessibilityEventObtain2.setSource(view, i);
        accessibilityEventObtain2.setPackageName(view.getContext().getPackageName());
        return accessibilityEventObtain2;
    }

    public final AccessibilityNodeInfoCompat c(int i) {
        AccessibilityNodeInfoCompat accessibilityNodeInfoCompatObtain = AccessibilityNodeInfoCompat.obtain();
        accessibilityNodeInfoCompatObtain.setEnabled(true);
        accessibilityNodeInfoCompatObtain.setFocusable(true);
        accessibilityNodeInfoCompatObtain.setClassName("android.view.View");
        Rect rect = k;
        accessibilityNodeInfoCompatObtain.setBoundsInParent(rect);
        accessibilityNodeInfoCompatObtain.setBoundsInScreen(rect);
        View view = this.f;
        accessibilityNodeInfoCompatObtain.setParent(view);
        l(accessibilityNodeInfoCompatObtain, i);
        if (accessibilityNodeInfoCompatObtain.getText() == null && accessibilityNodeInfoCompatObtain.getContentDescription() == null) {
            t31.b("Callbacks must add text or a content description in populateNodeForVirtualViewId()");
            return null;
        }
        Rect rect2 = this.b;
        accessibilityNodeInfoCompatObtain.getBoundsInParent(rect2);
        Rect rect3 = this.a;
        accessibilityNodeInfoCompatObtain.getBoundsInScreen(rect3);
        if (rect2.equals(rect) && rect3.equals(rect)) {
            t31.b("Callbacks must set parent bounds or screen bounds in populateNodeForVirtualViewId()");
            return null;
        }
        int actions = accessibilityNodeInfoCompatObtain.getActions();
        if ((actions & 64) != 0) {
            t31.b("Callbacks must not add ACTION_ACCESSIBILITY_FOCUS in populateNodeForVirtualViewId()");
            return null;
        }
        if ((actions & 128) != 0) {
            t31.b("Callbacks must not add ACTION_CLEAR_ACCESSIBILITY_FOCUS in populateNodeForVirtualViewId()");
            return null;
        }
        accessibilityNodeInfoCompatObtain.setPackageName(view.getContext().getPackageName());
        accessibilityNodeInfoCompatObtain.setSource(view, i);
        if (this.h == i) {
            accessibilityNodeInfoCompatObtain.setAccessibilityFocused(true);
            accessibilityNodeInfoCompatObtain.addAction(128);
        } else {
            accessibilityNodeInfoCompatObtain.setAccessibilityFocused(false);
            accessibilityNodeInfoCompatObtain.addAction(64);
        }
        boolean z = this.i == i;
        if (z) {
            accessibilityNodeInfoCompatObtain.addAction(2);
        } else if (accessibilityNodeInfoCompatObtain.isFocusable()) {
            accessibilityNodeInfoCompatObtain.addAction(1);
        }
        accessibilityNodeInfoCompatObtain.setFocused(z);
        int[] iArr = this.d;
        view.getLocationOnScreen(iArr);
        if (rect3.equals(rect)) {
            accessibilityNodeInfoCompatObtain.setBoundsInParent(rect2);
            Rect rect4 = new Rect();
            rect4.set(rect2);
            if (accessibilityNodeInfoCompatObtain.mParentVirtualDescendantId != -1) {
                AccessibilityNodeInfoCompat accessibilityNodeInfoCompatObtain2 = AccessibilityNodeInfoCompat.obtain();
                Rect rect5 = new Rect();
                for (int i2 = accessibilityNodeInfoCompatObtain.mParentVirtualDescendantId; i2 != -1; i2 = accessibilityNodeInfoCompatObtain2.mParentVirtualDescendantId) {
                    accessibilityNodeInfoCompatObtain2.setParent(view, -1);
                    accessibilityNodeInfoCompatObtain2.setBoundsInParent(rect);
                    l(accessibilityNodeInfoCompatObtain2, i2);
                    accessibilityNodeInfoCompatObtain2.getBoundsInParent(rect5);
                    rect4.offset(rect5.left, rect5.top);
                }
                accessibilityNodeInfoCompatObtain2.recycle();
            }
            view.getLocationOnScreen(iArr);
            rect4.offset(iArr[0] - view.getScrollX(), iArr[1] - view.getScrollY());
            accessibilityNodeInfoCompatObtain.setBoundsInScreen(rect4);
            accessibilityNodeInfoCompatObtain.getBoundsInScreen(rect3);
        }
        Rect rect6 = this.c;
        if (view.getLocalVisibleRect(rect6)) {
            rect6.offset(iArr[0] - view.getScrollX(), iArr[1] - view.getScrollY());
            if (rect3.intersect(rect6)) {
                accessibilityNodeInfoCompatObtain.setBoundsInScreen(rect3);
                if (!rect3.isEmpty() && view.getWindowVisibility() == 0) {
                    Object parent = view.getParent();
                    while (parent instanceof View) {
                        View view2 = (View) parent;
                        if (view2.getAlpha() > qf.HUE_RED && view2.getVisibility() == 0) {
                            parent = view2.getParent();
                        }
                    }
                    if (parent != null) {
                        accessibilityNodeInfoCompatObtain.setVisibleToUser(true);
                    }
                }
            }
        }
        return accessibilityNodeInfoCompatObtain;
    }

    public final boolean d(MotionEvent motionEvent) {
        int i;
        AccessibilityManager accessibilityManager = this.e;
        if (!accessibilityManager.isEnabled() || !accessibilityManager.isTouchExplorationEnabled()) {
            return false;
        }
        int action = motionEvent.getAction();
        if (action == 7 || action == 9) {
            int iE = e(motionEvent.getX(), motionEvent.getY());
            int i2 = this.j;
            if (i2 != iE) {
                this.j = iE;
                o(iE, 128);
                o(i2, 256);
            }
            if (iE == Integer.MIN_VALUE) {
                return false;
            }
        } else {
            if (action != 10 || (i = this.j) == Integer.MIN_VALUE) {
                return false;
            }
            if (i != Integer.MIN_VALUE) {
                this.j = Integer.MIN_VALUE;
                o(Integer.MIN_VALUE, 128);
                o(i, 256);
                return true;
            }
        }
        return true;
    }

    public abstract int e(float f, float f2);

    public abstract void f(ArrayList arrayList);

    public final void g(int i) {
        View view;
        ViewParent parent;
        if (i == Integer.MIN_VALUE || !this.e.isEnabled() || (parent = (view = this.f).getParent()) == null) {
            return;
        }
        AccessibilityEvent accessibilityEventB = b(i, 2048);
        accessibilityEventB.setContentChangeTypes(0);
        parent.requestSendAccessibilityEvent(view, accessibilityEventB);
    }

    @Override // androidx.core.view.AccessibilityDelegateCompat
    public final AccessibilityNodeProviderCompat getAccessibilityNodeProvider(View view) {
        p70 p70Var = this.g;
        if (p70Var != null) {
            return p70Var;
        }
        p70 p70Var2 = new p70(this);
        this.g = p70Var2;
        return p70Var2;
    }

    /* JADX WARN: Code duplicated, block: B:67:0x0145  */
    /* JADX WARN: Code duplicated, block: B:87:0x0199  */
    public final boolean h(int i, Rect rect) {
        Object obj;
        AccessibilityNodeInfoCompat accessibilityNodeInfoCompat;
        ArrayList arrayList = new ArrayList();
        f(arrayList);
        SparseArrayCompat sparseArrayCompat = new SparseArrayCompat();
        for (int i2 = 0; i2 < arrayList.size(); i2++) {
            sparseArrayCompat.put(((Integer) arrayList.get(i2)).intValue(), c(((Integer) arrayList.get(i2)).intValue()));
        }
        int i3 = this.i;
        AccessibilityNodeInfoCompat accessibilityNodeInfoCompat2 = i3 == Integer.MIN_VALUE ? null : (AccessibilityNodeInfoCompat) sparseArrayCompat.get(i3);
        qc qcVar = l;
        rc rcVar = m;
        View view = this.f;
        if (i == 1 || i == 2) {
            boolean z = view.getLayoutDirection() == 1;
            rcVar.getClass();
            int size = sparseArrayCompat.size();
            ArrayList arrayList2 = new ArrayList(size);
            for (int i4 = 0; i4 < size; i4++) {
                arrayList2.add((AccessibilityNodeInfoCompat) sparseArrayCompat.valueAt(i4));
            }
            Collections.sort(arrayList2, new cb0(z, qcVar));
            if (i == 1) {
                int size2 = arrayList2.size();
                if (accessibilityNodeInfoCompat2 != null) {
                    size2 = arrayList2.indexOf(accessibilityNodeInfoCompat2);
                }
                int i5 = size2 - 1;
                if (i5 >= 0) {
                    obj = arrayList2.get(i5);
                } else {
                    obj = null;
                }
            } else {
                if (i != 2) {
                    jj1.h("direction must be one of {FOCUS_FORWARD, FOCUS_BACKWARD}.");
                    return false;
                }
                int size3 = arrayList2.size();
                int iLastIndexOf = (accessibilityNodeInfoCompat2 != null ? arrayList2.lastIndexOf(accessibilityNodeInfoCompat2) : -1) + 1;
                if (iLastIndexOf < size3) {
                    obj = arrayList2.get(iLastIndexOf);
                } else {
                    obj = null;
                }
            }
            accessibilityNodeInfoCompat = (AccessibilityNodeInfoCompat) obj;
        } else {
            if (i != 17 && i != 33 && i != 66 && i != 130) {
                jj1.h("direction must be one of {FOCUS_FORWARD, FOCUS_BACKWARD, FOCUS_UP, FOCUS_DOWN, FOCUS_LEFT, FOCUS_RIGHT}.");
                return false;
            }
            Rect rect2 = new Rect();
            int i6 = this.i;
            if (i6 != Integer.MIN_VALUE) {
                i(i6).getBoundsInScreen(rect2);
            } else if (rect != null) {
                rect2.set(rect);
            } else {
                int width = view.getWidth();
                int height = view.getHeight();
                if (i == 17) {
                    rect2.set(width, 0, width, height);
                } else if (i == 33) {
                    rect2.set(0, height, width, height);
                } else if (i == 66) {
                    rect2.set(-1, 0, -1, height);
                } else {
                    if (i != 130) {
                        jj1.h("direction must be one of {FOCUS_UP, FOCUS_DOWN, FOCUS_LEFT, FOCUS_RIGHT}.");
                        return false;
                    }
                    rect2.set(0, -1, width, -1);
                }
            }
            Rect rect3 = new Rect(rect2);
            if (i == 17) {
                rect3.offset(rect2.width() + 1, 0);
            } else if (i == 33) {
                rect3.offset(0, rect2.height() + 1);
            } else if (i == 66) {
                rect3.offset(-(rect2.width() + 1), 0);
            } else {
                if (i != 130) {
                    jj1.h("direction must be one of {FOCUS_UP, FOCUS_DOWN, FOCUS_LEFT, FOCUS_RIGHT}.");
                    return false;
                }
                rect3.offset(0, -(rect2.height() + 1));
            }
            rcVar.getClass();
            int size4 = sparseArrayCompat.size();
            Rect rect4 = new Rect();
            accessibilityNodeInfoCompat = null;
            for (int i7 = 0; i7 < size4; i7++) {
                AccessibilityNodeInfoCompat accessibilityNodeInfoCompat3 = (AccessibilityNodeInfoCompat) sparseArrayCompat.valueAt(i7);
                if (accessibilityNodeInfoCompat3 != accessibilityNodeInfoCompat2) {
                    qcVar.getClass();
                    accessibilityNodeInfoCompat3.getBoundsInScreen(rect4);
                    if (im0.q(i, rect2, rect4)) {
                        if (!im0.q(i, rect2, rect3) || im0.d(i, rect2, rect4, rect3)) {
                            rect3.set(rect4);
                            accessibilityNodeInfoCompat = accessibilityNodeInfoCompat3;
                        } else if (!im0.d(i, rect2, rect3, rect4)) {
                            int iR = im0.r(i, rect2, rect4);
                            int iS = im0.s(i, rect2, rect4);
                            int i8 = (iS * iS) + (iR * 13 * iR);
                            int iR2 = im0.r(i, rect2, rect3);
                            int iS2 = im0.s(i, rect2, rect3);
                            if (i8 < (iS2 * iS2) + (iR2 * 13 * iR2)) {
                                rect3.set(rect4);
                                accessibilityNodeInfoCompat = accessibilityNodeInfoCompat3;
                            }
                        }
                    }
                }
            }
        }
        AccessibilityNodeInfoCompat accessibilityNodeInfoCompat4 = accessibilityNodeInfoCompat;
        return n(accessibilityNodeInfoCompat4 != null ? sparseArrayCompat.keyAt(sparseArrayCompat.indexOfValue(accessibilityNodeInfoCompat4)) : Integer.MIN_VALUE);
    }

    public final AccessibilityNodeInfoCompat i(int i) {
        if (i != -1) {
            return c(i);
        }
        View view = this.f;
        AccessibilityNodeInfoCompat accessibilityNodeInfoCompatObtain = AccessibilityNodeInfoCompat.obtain(view);
        ViewCompat.onInitializeAccessibilityNodeInfo(view, accessibilityNodeInfoCompatObtain);
        ArrayList arrayList = new ArrayList();
        f(arrayList);
        if (accessibilityNodeInfoCompatObtain.getChildCount() > 0 && arrayList.size() > 0) {
            t31.b("Views cannot have both real and virtual children");
            return null;
        }
        int size = arrayList.size();
        for (int i2 = 0; i2 < size; i2++) {
            accessibilityNodeInfoCompatObtain.addChild(view, ((Integer) arrayList.get(i2)).intValue());
        }
        return accessibilityNodeInfoCompatObtain;
    }

    public abstract boolean j(int i, int i2, Bundle bundle);

    public abstract void l(AccessibilityNodeInfoCompat accessibilityNodeInfoCompat, int i);

    public final boolean n(int i) {
        int i2;
        View view = this.f;
        if ((!view.isFocused() && !view.requestFocus()) || (i2 = this.i) == i) {
            return false;
        }
        if (i2 != Integer.MIN_VALUE) {
            a(i2);
        }
        if (i == Integer.MIN_VALUE) {
            return false;
        }
        this.i = i;
        m(i, true);
        o(i, 8);
        return true;
    }

    public final void o(int i, int i2) {
        View view;
        ViewParent parent;
        if (i == Integer.MIN_VALUE || !this.e.isEnabled() || (parent = (view = this.f).getParent()) == null) {
            return;
        }
        parent.requestSendAccessibilityEvent(view, b(i, i2));
    }

    @Override // androidx.core.view.AccessibilityDelegateCompat
    public final void onInitializeAccessibilityNodeInfo(View view, AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        super.onInitializeAccessibilityNodeInfo(view, accessibilityNodeInfoCompat);
        k(accessibilityNodeInfoCompat);
    }

    public void k(AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
    }

    public void m(int i, boolean z) {
    }
}
