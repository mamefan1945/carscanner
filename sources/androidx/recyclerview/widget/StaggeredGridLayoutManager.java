package androidx.recyclerview.widget;

import android.content.Context;
import android.graphics.PointF;
import android.graphics.Rect;
import android.os.Parcelable;
import android.util.AttributeSet;
import android.view.View;
import android.view.ViewGroup;
import android.view.accessibility.AccessibilityEvent;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import defpackage.g9;
import defpackage.h2;
import defpackage.jj1;
import defpackage.nx1;
import defpackage.ox1;
import defpackage.px1;
import defpackage.qf;
import defpackage.qx1;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.BitSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class StaggeredGridLayoutManager extends RecyclerView.LayoutManager implements u0 {

    @Deprecated
    public static final int GAP_HANDLING_LAZY = 1;
    public static final int GAP_HANDLING_MOVE_ITEMS_BETWEEN_SPANS = 2;
    public static final int GAP_HANDLING_NONE = 0;
    public static final int HORIZONTAL = 0;
    public static final int VERTICAL = 1;
    public final int a;
    public final qx1[] b;
    public final OrientationHelper c;
    public final OrientationHelper d;
    public final int e;
    public int f;
    public final a0 g;
    public boolean h;
    public final BitSet j;
    public final g9 m;
    public final byte n;
    public boolean o;
    public boolean p;
    public px1 q;
    public final Rect r;
    public final nx1 s;
    public final boolean t;
    public int[] u;
    public final h2 v;
    public boolean i = false;
    public int k = -1;
    public int l = Integer.MIN_VALUE;

    public StaggeredGridLayoutManager(Context context, AttributeSet attributeSet, int i, int i2) {
        this.a = -1;
        this.h = false;
        g9 g9Var = new g9((byte) 19, false);
        this.m = g9Var;
        this.n = (byte) 2;
        this.r = new Rect();
        this.s = new nx1(this);
        this.t = true;
        this.v = new h2(this, (byte) 16);
        RecyclerView.LayoutManager.Properties properties = RecyclerView.LayoutManager.getProperties(context, attributeSet, i, i2);
        int i3 = properties.orientation;
        if (i3 != 0 && i3 != 1) {
            jj1.h("invalid orientation.");
            throw null;
        }
        assertNotInLayoutOrScroll(null);
        if (i3 != this.e) {
            this.e = i3;
            OrientationHelper orientationHelper = this.c;
            this.c = this.d;
            this.d = orientationHelper;
            requestLayout();
        }
        int i4 = properties.spanCount;
        assertNotInLayoutOrScroll(null);
        if (i4 != this.a) {
            g9Var.q();
            requestLayout();
            this.a = i4;
            this.j = new BitSet(this.a);
            this.b = new qx1[this.a];
            for (int i5 = 0; i5 < this.a; i5++) {
                this.b[i5] = new qx1(this, i5);
            }
            requestLayout();
        }
        boolean z = properties.reverseLayout;
        assertNotInLayoutOrScroll(null);
        px1 px1Var = this.q;
        if (px1Var != null && px1Var.h != z) {
            px1Var.h = z;
        }
        this.h = z;
        requestLayout();
        a0 a0Var = new a0();
        a0Var.a = true;
        a0Var.f = 0;
        a0Var.g = 0;
        this.g = a0Var;
        this.c = OrientationHelper.createOrientationHelper(this, this.e);
        this.d = OrientationHelper.createOrientationHelper(this, 1 - this.e);
    }

    public static int B(int i, int i2, int i3) {
        int mode;
        return (!(i2 == 0 && i3 == 0) && ((mode = View.MeasureSpec.getMode(i)) == Integer.MIN_VALUE || mode == 1073741824)) ? View.MeasureSpec.makeMeasureSpec(Math.max(0, (View.MeasureSpec.getSize(i) - i2) - i3), mode) : i;
    }

    public final void A(qx1 qx1Var, int i, int i2) {
        int i3 = qx1Var.d;
        int i4 = qx1Var.e;
        BitSet bitSet = this.j;
        if (i != -1) {
            int i5 = qx1Var.c;
            if (i5 == Integer.MIN_VALUE) {
                qx1Var.a();
                i5 = qx1Var.c;
            }
            if (i5 - i3 >= i2) {
                bitSet.set(i4, false);
                return;
            }
            return;
        }
        int i6 = qx1Var.b;
        if (i6 == Integer.MIN_VALUE) {
            View view = (View) qx1Var.a.get(0);
            c1 c1Var = (c1) view.getLayoutParams();
            qx1Var.b = qx1Var.f.c.getDecoratedStart(view);
            c1Var.getClass();
            i6 = qx1Var.b;
        }
        if (i6 + i3 <= i2) {
            bitSet.set(i4, false);
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void assertNotInLayoutOrScroll(String str) {
        if (this.q == null) {
            super.assertNotInLayoutOrScroll(str);
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final boolean canScrollHorizontally() {
        return this.e == 0;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final boolean canScrollVertically() {
        return this.e == 1;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final boolean checkLayoutParams(RecyclerView.LayoutParams layoutParams) {
        return layoutParams instanceof c1;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void collectAdjacentPrefetchPositions(int i, int i2, RecyclerView.State state, RecyclerView.LayoutManager.LayoutPrefetchRegistry layoutPrefetchRegistry) {
        a0 a0Var;
        int iF;
        if (this.e != 0) {
            i = i2;
        }
        if (getChildCount() == 0 || i == 0) {
            return;
        }
        t(i, state);
        int[] iArr = this.u;
        int i3 = this.a;
        if (iArr == null || iArr.length < i3) {
            this.u = new int[i3];
        }
        int i4 = 0;
        int i5 = 0;
        while (true) {
            a0Var = this.g;
            if (i4 >= i3) {
                break;
            }
            int i6 = a0Var.d;
            qx1[] qx1VarArr = this.b;
            if (i6 == -1) {
                int i7 = a0Var.f;
                iF = i7 - qx1VarArr[i4].h(i7);
            } else {
                iF = qx1VarArr[i4].f(a0Var.g) - a0Var.g;
            }
            if (iF >= 0) {
                this.u[i5] = iF;
                i5++;
            }
            i4++;
        }
        Arrays.sort(this.u, 0, i5);
        for (int i8 = 0; i8 < i5; i8++) {
            int i9 = a0Var.c;
            if (i9 < 0 || i9 >= state.getItemCount()) {
                return;
            }
            layoutPrefetchRegistry.addPosition(a0Var.c, this.u[i8]);
            a0Var.c += a0Var.d;
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final int computeHorizontalScrollExtent(RecyclerView.State state) {
        if (getChildCount() == 0) {
            return 0;
        }
        boolean z = !this.t;
        return y0.a(state, this.c, h(z), g(z), this, this.t);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final int computeHorizontalScrollOffset(RecyclerView.State state) {
        return e(state);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final int computeHorizontalScrollRange(RecyclerView.State state) {
        if (getChildCount() == 0) {
            return 0;
        }
        boolean z = !this.t;
        return y0.c(state, this.c, h(z), g(z), this, this.t);
    }

    /* JADX WARN: Code duplicated, block: B:6:0x000c  */
    @Override // androidx.recyclerview.widget.u0
    public final PointF computeScrollVectorForPosition(int i) {
        int i2 = -1;
        if (getChildCount() != 0) {
            if ((i < k()) == this.i) {
                i2 = 1;
            }
        } else if (this.i) {
            i2 = 1;
        }
        PointF pointF = new PointF();
        if (i2 == 0) {
            return null;
        }
        if (this.e == 0) {
            pointF.x = i2;
            pointF.y = qf.HUE_RED;
            return pointF;
        }
        pointF.x = qf.HUE_RED;
        pointF.y = i2;
        return pointF;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final int computeVerticalScrollExtent(RecyclerView.State state) {
        if (getChildCount() == 0) {
            return 0;
        }
        boolean z = !this.t;
        return y0.a(state, this.c, h(z), g(z), this, this.t);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final int computeVerticalScrollOffset(RecyclerView.State state) {
        return e(state);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final int computeVerticalScrollRange(RecyclerView.State state) {
        if (getChildCount() == 0) {
            return 0;
        }
        boolean z = !this.t;
        return y0.c(state, this.c, h(z), g(z), this, this.t);
    }

    public final boolean d() {
        int iK;
        if (getChildCount() != 0 && this.n != 0 && isAttachedToWindow()) {
            if (this.i) {
                iK = l();
                k();
            } else {
                iK = k();
                l();
            }
            if (iK == 0 && p() != null) {
                this.m.q();
                requestSimpleAnimationsInNextLayout();
                requestLayout();
                return true;
            }
        }
        return false;
    }

    public final int e(RecyclerView.State state) {
        if (getChildCount() == 0) {
            return 0;
        }
        boolean z = !this.t;
        return y0.b(state, this.c, h(z), g(z), this, this.t, this.i);
    }

    /* JADX WARN: Type inference failed for: r3v24 */
    /* JADX WARN: Type inference failed for: r3v7 */
    /* JADX WARN: Type inference failed for: r3v8, types: [boolean, int] */
    public final int f(RecyclerView.Recycler recycler, a0 a0Var, RecyclerView.State state) {
        int i;
        int i2;
        qx1[] qx1VarArr;
        int iM;
        qx1[] qx1VarArr2;
        BitSet bitSet;
        qx1 qx1Var;
        ?? r3;
        int iH;
        int decoratedMeasurement;
        int decoratedMeasurement2;
        int endAfterPadding;
        View view;
        BitSet bitSet2;
        int i3;
        int i4;
        int i5;
        StaggeredGridLayoutManager staggeredGridLayoutManager = this;
        RecyclerView.Recycler recycler2 = recycler;
        BitSet bitSet3 = staggeredGridLayoutManager.j;
        int i6 = staggeredGridLayoutManager.a;
        bitSet3.set(0, i6, true);
        a0 a0Var2 = staggeredGridLayoutManager.g;
        if (a0Var2.i) {
            i = a0Var.e;
            i2 = i == 1 ? Integer.MAX_VALUE : Integer.MIN_VALUE;
        } else {
            i = a0Var.e;
            i2 = i == 1 ? a0Var.g + a0Var.b : a0Var.f - a0Var.b;
        }
        int i7 = 0;
        while (true) {
            qx1VarArr = staggeredGridLayoutManager.b;
            if (i7 >= i6) {
                break;
            }
            if (!qx1VarArr[i7].a.isEmpty()) {
                staggeredGridLayoutManager.A(qx1VarArr[i7], i, i2);
            }
            i7++;
        }
        boolean z = staggeredGridLayoutManager.i;
        OrientationHelper orientationHelper = staggeredGridLayoutManager.c;
        int endAfterPadding2 = z ? orientationHelper.getEndAfterPadding() : orientationHelper.getStartAfterPadding();
        boolean z2 = false;
        while (true) {
            int i8 = a0Var.c;
            if (i8 < 0 || i8 >= state.getItemCount() || (!a0Var2.i && bitSet3.isEmpty())) {
                break;
            }
            View viewForPosition = recycler2.getViewForPosition(a0Var.c);
            a0Var.c += a0Var.d;
            c1 c1Var = (c1) viewForPosition.getLayoutParams();
            int viewLayoutPosition = c1Var.getViewLayoutPosition();
            g9 g9Var = staggeredGridLayoutManager.m;
            int[] iArr = (int[]) g9Var.b;
            int i9 = (iArr == null || viewLayoutPosition >= iArr.length) ? -1 : iArr[viewLayoutPosition];
            if (i9 == -1) {
                if (staggeredGridLayoutManager.s(a0Var.e)) {
                    i4 = i6 - 1;
                    i3 = -1;
                    i5 = -1;
                } else {
                    i3 = i6;
                    i4 = 0;
                    i5 = 1;
                }
                qx1VarArr2 = qx1VarArr;
                qx1 qx1Var2 = null;
                if (a0Var.e == 1) {
                    int startAfterPadding = orientationHelper.getStartAfterPadding();
                    int i10 = Integer.MAX_VALUE;
                    while (i4 != i3) {
                        int i11 = i4;
                        qx1 qx1Var3 = qx1VarArr2[i11];
                        BitSet bitSet4 = bitSet3;
                        int iF = qx1Var3.f(startAfterPadding);
                        if (iF < i10) {
                            i10 = iF;
                            qx1Var2 = qx1Var3;
                        }
                        i4 = i11 + i5;
                        bitSet3 = bitSet4;
                    }
                    bitSet = bitSet3;
                } else {
                    bitSet = bitSet3;
                    int endAfterPadding3 = orientationHelper.getEndAfterPadding();
                    int i12 = Integer.MIN_VALUE;
                    while (i4 != i3) {
                        qx1 qx1Var4 = qx1VarArr2[i4];
                        int i13 = i4;
                        int iH2 = qx1Var4.h(endAfterPadding3);
                        if (iH2 > i12) {
                            qx1Var2 = qx1Var4;
                            i12 = iH2;
                        }
                        i4 = i13 + i5;
                    }
                }
                qx1Var = qx1Var2;
                g9Var.r(viewLayoutPosition);
                ((int[]) g9Var.b)[viewLayoutPosition] = qx1Var.e;
            } else {
                qx1VarArr2 = qx1VarArr;
                bitSet = bitSet3;
                qx1Var = qx1VarArr2[i9];
            }
            qx1 qx1Var5 = qx1Var;
            c1Var.e = qx1Var5;
            if (a0Var.e == 1) {
                staggeredGridLayoutManager.addView(viewForPosition);
                r3 = 0;
            } else {
                r3 = 0;
                staggeredGridLayoutManager.addView(viewForPosition, 0);
            }
            int i14 = staggeredGridLayoutManager.e;
            if (i14 == 1) {
                staggeredGridLayoutManager.q(viewForPosition, RecyclerView.LayoutManager.getChildMeasureSpec(staggeredGridLayoutManager.f, staggeredGridLayoutManager.getWidthMode(), r3, ((ViewGroup.MarginLayoutParams) c1Var).width, r3), RecyclerView.LayoutManager.getChildMeasureSpec(staggeredGridLayoutManager.getHeight(), staggeredGridLayoutManager.getHeightMode(), staggeredGridLayoutManager.getPaddingBottom() + staggeredGridLayoutManager.getPaddingTop(), ((ViewGroup.MarginLayoutParams) c1Var).height, true));
            } else {
                staggeredGridLayoutManager.q(viewForPosition, RecyclerView.LayoutManager.getChildMeasureSpec(staggeredGridLayoutManager.getWidth(), staggeredGridLayoutManager.getWidthMode(), staggeredGridLayoutManager.getPaddingRight() + staggeredGridLayoutManager.getPaddingLeft(), ((ViewGroup.MarginLayoutParams) c1Var).width, true), RecyclerView.LayoutManager.getChildMeasureSpec(staggeredGridLayoutManager.f, staggeredGridLayoutManager.getHeightMode(), 0, ((ViewGroup.MarginLayoutParams) c1Var).height, false));
            }
            if (a0Var.e == 1) {
                decoratedMeasurement = qx1Var5.f(endAfterPadding2);
                iH = orientationHelper.getDecoratedMeasurement(viewForPosition) + decoratedMeasurement;
            } else {
                iH = qx1Var5.h(endAfterPadding2);
                decoratedMeasurement = iH - orientationHelper.getDecoratedMeasurement(viewForPosition);
            }
            int i15 = a0Var.e;
            qx1 qx1Var6 = c1Var.e;
            if (i15 == 1) {
                qx1Var6.getClass();
                c1 c1Var2 = (c1) viewForPosition.getLayoutParams();
                c1Var2.e = qx1Var6;
                ArrayList arrayList = qx1Var6.a;
                arrayList.add(viewForPosition);
                qx1Var6.c = Integer.MIN_VALUE;
                if (arrayList.size() == 1) {
                    qx1Var6.b = Integer.MIN_VALUE;
                }
                if (c1Var2.isItemRemoved() || c1Var2.isItemChanged()) {
                    qx1Var6.d = qx1Var6.f.c.getDecoratedMeasurement(viewForPosition) + qx1Var6.d;
                }
            } else {
                qx1Var6.getClass();
                c1 c1Var3 = (c1) viewForPosition.getLayoutParams();
                c1Var3.e = qx1Var6;
                ArrayList arrayList2 = qx1Var6.a;
                arrayList2.add(0, viewForPosition);
                qx1Var6.b = Integer.MIN_VALUE;
                if (arrayList2.size() == 1) {
                    qx1Var6.c = Integer.MIN_VALUE;
                }
                if (c1Var3.isItemRemoved() || c1Var3.isItemChanged()) {
                    qx1Var6.d = qx1Var6.f.c.getDecoratedMeasurement(viewForPosition) + qx1Var6.d;
                }
            }
            boolean zIsLayoutRTL = staggeredGridLayoutManager.isLayoutRTL();
            OrientationHelper orientationHelper2 = staggeredGridLayoutManager.d;
            if (zIsLayoutRTL && i14 == 1) {
                endAfterPadding = orientationHelper2.getEndAfterPadding() - (((i6 - 1) - qx1Var5.e) * staggeredGridLayoutManager.f);
                decoratedMeasurement2 = endAfterPadding - orientationHelper2.getDecoratedMeasurement(viewForPosition);
            } else {
                int startAfterPadding2 = (qx1Var5.e * staggeredGridLayoutManager.f) + orientationHelper2.getStartAfterPadding();
                int decoratedMeasurement3 = orientationHelper2.getDecoratedMeasurement(viewForPosition) + startAfterPadding2;
                decoratedMeasurement2 = startAfterPadding2;
                endAfterPadding = decoratedMeasurement3;
            }
            if (i14 == 1) {
                view = viewForPosition;
                staggeredGridLayoutManager.layoutDecoratedWithMargins(view, decoratedMeasurement2, decoratedMeasurement, endAfterPadding, iH);
                staggeredGridLayoutManager = this;
            } else {
                view = viewForPosition;
                staggeredGridLayoutManager.layoutDecoratedWithMargins(view, decoratedMeasurement, decoratedMeasurement2, iH, endAfterPadding);
            }
            staggeredGridLayoutManager.A(qx1Var5, a0Var2.e, i2);
            staggeredGridLayoutManager.u(recycler, a0Var2);
            if (a0Var2.h && view.hasFocusable()) {
                bitSet2 = bitSet;
                bitSet2.set(qx1Var5.e, false);
            } else {
                bitSet2 = bitSet;
            }
            bitSet3 = bitSet2;
            endAfterPadding2 = endAfterPadding2;
            z2 = true;
            qx1VarArr = qx1VarArr2;
            i6 = i6;
            recycler2 = recycler;
            orientationHelper = orientationHelper;
        }
        OrientationHelper orientationHelper3 = orientationHelper;
        RecyclerView.Recycler recycler3 = recycler2;
        if (!z2) {
            staggeredGridLayoutManager.u(recycler3, a0Var2);
        }
        if (a0Var2.e == -1) {
            iM = orientationHelper3.getStartAfterPadding() - staggeredGridLayoutManager.n(orientationHelper3.getStartAfterPadding());
        } else {
            iM = staggeredGridLayoutManager.m(orientationHelper3.getEndAfterPadding()) - orientationHelper3.getEndAfterPadding();
        }
        if (iM > 0) {
            return Math.min(a0Var.b, iM);
        }
        return 0;
    }

    public final View g(boolean z) {
        int startAfterPadding = this.c.getStartAfterPadding();
        int endAfterPadding = this.c.getEndAfterPadding();
        View view = null;
        for (int childCount = getChildCount() - 1; childCount >= 0; childCount--) {
            View childAt = getChildAt(childCount);
            int decoratedStart = this.c.getDecoratedStart(childAt);
            int decoratedEnd = this.c.getDecoratedEnd(childAt);
            if (decoratedEnd > startAfterPadding && decoratedStart < endAfterPadding) {
                if (decoratedEnd <= endAfterPadding || !z) {
                    return childAt;
                }
                if (view == null) {
                    view = childAt;
                }
            }
        }
        return view;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final RecyclerView.LayoutParams generateDefaultLayoutParams() {
        return this.e == 0 ? new c1(-2, -1) : new c1(-1, -2);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final RecyclerView.LayoutParams generateLayoutParams(ViewGroup.LayoutParams layoutParams) {
        return layoutParams instanceof ViewGroup.MarginLayoutParams ? new c1((ViewGroup.MarginLayoutParams) layoutParams) : new c1(layoutParams);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final int getColumnCountForAccessibility(RecyclerView.Recycler recycler, RecyclerView.State state) {
        if (this.e == 1) {
            return Math.min(this.a, state.getItemCount());
        }
        return -1;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final int getRowCountForAccessibility(RecyclerView.Recycler recycler, RecyclerView.State state) {
        if (this.e == 0) {
            return Math.min(this.a, state.getItemCount());
        }
        return -1;
    }

    public final View h(boolean z) {
        int startAfterPadding = this.c.getStartAfterPadding();
        int endAfterPadding = this.c.getEndAfterPadding();
        int childCount = getChildCount();
        View view = null;
        for (int i = 0; i < childCount; i++) {
            View childAt = getChildAt(i);
            int decoratedStart = this.c.getDecoratedStart(childAt);
            if (this.c.getDecoratedEnd(childAt) > startAfterPadding && decoratedStart < endAfterPadding) {
                if (decoratedStart >= startAfterPadding || !z) {
                    return childAt;
                }
                if (view == null) {
                    view = childAt;
                }
            }
        }
        return view;
    }

    public final void i(RecyclerView.Recycler recycler, RecyclerView.State state, boolean z) {
        int endAfterPadding;
        int iM = m(Integer.MIN_VALUE);
        if (iM != Integer.MIN_VALUE && (endAfterPadding = this.c.getEndAfterPadding() - iM) > 0) {
            int i = endAfterPadding - (-scrollBy(-endAfterPadding, recycler, state));
            if (!z || i <= 0) {
                return;
            }
            this.c.offsetChildren(i);
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final boolean isAutoMeasureEnabled() {
        return this.n != 0;
    }

    public final boolean isLayoutRTL() {
        return getLayoutDirection() == 1;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final boolean isLayoutReversed() {
        return this.h;
    }

    public final void j(RecyclerView.Recycler recycler, RecyclerView.State state, boolean z) {
        int startAfterPadding;
        int iN = n(Integer.MAX_VALUE);
        if (iN != Integer.MAX_VALUE && (startAfterPadding = iN - this.c.getStartAfterPadding()) > 0) {
            int iScrollBy = startAfterPadding - scrollBy(startAfterPadding, recycler, state);
            if (!z || iScrollBy <= 0) {
                return;
            }
            this.c.offsetChildren(-iScrollBy);
        }
    }

    public final int k() {
        if (getChildCount() == 0) {
            return 0;
        }
        return getPosition(getChildAt(0));
    }

    public final int l() {
        int childCount = getChildCount();
        if (childCount == 0) {
            return 0;
        }
        return getPosition(getChildAt(childCount - 1));
    }

    public final int m(int i) {
        int iF = this.b[0].f(i);
        for (int i2 = 1; i2 < this.a; i2++) {
            int iF2 = this.b[i2].f(i);
            if (iF2 > iF) {
                iF = iF2;
            }
        }
        return iF;
    }

    public final int n(int i) {
        int iH = this.b[0].h(i);
        for (int i2 = 1; i2 < this.a; i2++) {
            int iH2 = this.b[i2].h(i);
            if (iH2 < iH) {
                iH = iH2;
            }
        }
        return iH;
    }

    /* JADX WARN: Code duplicated, block: B:21:0x0035  */
    /* JADX WARN: Code duplicated, block: B:22:0x0037 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:24:0x003a  */
    /* JADX WARN: Code duplicated, block: B:26:0x0041  */
    /* JADX WARN: Code duplicated, block: B:29:0x0050 A[LOOP:0: B:25:0x003f->B:29:0x0050, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:30:0x0053 A[EDGE_INSN: B:30:0x0053->B:31:0x0054 BREAK  A[LOOP:0: B:25:0x003f->B:29:0x0050]] */
    /* JADX WARN: Code duplicated, block: B:32:0x0056  */
    /* JADX WARN: Code duplicated, block: B:35:0x0068  */
    /* JADX WARN: Code duplicated, block: B:38:0x0077 A[LOOP:1: B:34:0x0066->B:38:0x0077, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:41:0x007d  */
    /* JADX WARN: Code duplicated, block: B:44:0x0096  */
    /* JADX WARN: Code duplicated, block: B:45:0x00a0  */
    /* JADX WARN: Code duplicated, block: B:47:0x00af  */
    /* JADX WARN: Code duplicated, block: B:49:0x00b2 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:51:0x00b5  */
    /* JADX WARN: Code duplicated, block: B:52:0x00bc  */
    /* JADX WARN: Code duplicated, block: B:53:0x00c0  */
    /* JADX WARN: Code duplicated, block: B:56:0x00c6  */
    /* JADX WARN: Code duplicated, block: B:58:0x00ca  */
    /* JADX WARN: Code duplicated, block: B:59:0x00cf  */
    /* JADX WARN: Code duplicated, block: B:61:0x00d5  */
    /* JADX WARN: Code duplicated, block: B:63:0x0053 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:64:0x0054 A[EDGE_INSN: B:64:0x0054->B:31:0x0054 BREAK  A[LOOP:0: B:25:0x003f->B:29:0x0050], SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:65:0x007a A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:66:0x007b A[EDGE_INSN: B:66:0x007b->B:40:0x007b BREAK  A[LOOP:1: B:34:0x0066->B:38:0x0077], SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:67:? A[RETURN, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:68:? A[RETURN, SYNTHETIC] */
    public final void o(int i, int i2, int i3) {
        int i4;
        int i5;
        g9 g9Var;
        int[] iArr;
        int iL;
        ArrayList arrayList;
        ox1 ox1Var;
        int size;
        int i6;
        int i7;
        int size2;
        int[] iArr2;
        int iL2 = this.i ? l() : k();
        if (i3 == 8) {
            if (i < i2) {
                i4 = i2 + 1;
            } else {
                i4 = i + 1;
                i5 = i2;
            }
            g9Var = this.m;
            iArr = (int[]) g9Var.b;
            if (iArr != null && i5 < iArr.length) {
                arrayList = (ArrayList) g9Var.c;
                if (arrayList != null) {
                    if (arrayList == null) {
                        size2 = arrayList.size() - 1;
                        while (true) {
                            if (size2 >= 0) {
                                ox1Var = null;
                                break;
                            }
                            ox1Var = (ox1) ((ArrayList) g9Var.c).get(size2);
                            if (ox1Var.a == i5) {
                                break;
                            } else {
                                size2--;
                            }
                        }
                    } else {
                        ox1Var = null;
                        break;
                    }
                    if (ox1Var != null) {
                        ((ArrayList) g9Var.c).remove(ox1Var);
                    }
                    size = ((ArrayList) g9Var.c).size();
                    i6 = 0;
                    while (true) {
                        if (i6 < size) {
                            i6 = -1;
                            break;
                        } else if (((ox1) ((ArrayList) g9Var.c).get(i6)).a >= i5) {
                            break;
                        } else {
                            i6++;
                        }
                    }
                    if (i6 != -1) {
                        ox1 ox1Var2 = (ox1) ((ArrayList) g9Var.c).get(i6);
                        ((ArrayList) g9Var.c).remove(i6);
                        i7 = ox1Var2.a;
                    } else {
                        i7 = -1;
                    }
                } else {
                    i7 = -1;
                }
                iArr2 = (int[]) g9Var.b;
                if (i7 == -1) {
                    Arrays.fill(iArr2, i5, iArr2.length, -1);
                    int length = ((int[]) g9Var.b).length;
                } else {
                    Arrays.fill((int[]) g9Var.b, i5, Math.min(i7 + 1, iArr2.length), -1);
                }
            }
            if (i3 != 1) {
                g9Var.w(i, i2);
            } else if (i3 != 2) {
                g9Var.x(i, i2);
            } else if (i3 == 8) {
                g9Var.x(i, 1);
                g9Var.w(i2, 1);
            }
            if (i4 <= iL2) {
                return;
            }
            if (this.i) {
                iL = k();
            } else {
                iL = l();
            }
            if (i5 <= iL) {
                requestLayout();
            }
        }
        i4 = i + i2;
        i5 = i;
        g9Var = this.m;
        iArr = (int[]) g9Var.b;
        if (iArr != null) {
            arrayList = (ArrayList) g9Var.c;
            if (arrayList != null) {
                if (arrayList == null) {
                    size2 = arrayList.size() - 1;
                    while (true) {
                        if (size2 >= 0) {
                            ox1Var = null;
                            break;
                        }
                        ox1Var = (ox1) ((ArrayList) g9Var.c).get(size2);
                        if (ox1Var.a == i5) {
                            break;
                            break;
                        }
                        size2--;
                    }
                } else {
                    ox1Var = null;
                    break;
                }
                if (ox1Var != null) {
                    ((ArrayList) g9Var.c).remove(ox1Var);
                }
                size = ((ArrayList) g9Var.c).size();
                i6 = 0;
                while (true) {
                    if (i6 < size) {
                        i6 = -1;
                        break;
                    } else {
                        if (((ox1) ((ArrayList) g9Var.c).get(i6)).a >= i5) {
                            break;
                            break;
                        }
                        i6++;
                    }
                }
                if (i6 != -1) {
                    ox1 ox1Var3 = (ox1) ((ArrayList) g9Var.c).get(i6);
                    ((ArrayList) g9Var.c).remove(i6);
                    i7 = ox1Var3.a;
                } else {
                    i7 = -1;
                }
            } else {
                i7 = -1;
            }
            iArr2 = (int[]) g9Var.b;
            if (i7 == -1) {
                Arrays.fill(iArr2, i5, iArr2.length, -1);
                int length2 = ((int[]) g9Var.b).length;
            } else {
                Arrays.fill((int[]) g9Var.b, i5, Math.min(i7 + 1, iArr2.length), -1);
            }
        }
        if (i3 != 1) {
            g9Var.w(i, i2);
        } else if (i3 != 2) {
            g9Var.x(i, i2);
        } else if (i3 == 8) {
            g9Var.x(i, 1);
            g9Var.w(i2, 1);
        }
        if (i4 <= iL2) {
            return;
        }
        if (this.i) {
            iL = k();
        } else {
            iL = l();
        }
        if (i5 <= iL) {
            requestLayout();
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void offsetChildrenHorizontal(int i) {
        super.offsetChildrenHorizontal(i);
        for (int i2 = 0; i2 < this.a; i2++) {
            qx1 qx1Var = this.b[i2];
            int i3 = qx1Var.b;
            if (i3 != Integer.MIN_VALUE) {
                qx1Var.b = i3 + i;
            }
            int i4 = qx1Var.c;
            if (i4 != Integer.MIN_VALUE) {
                qx1Var.c = i4 + i;
            }
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void offsetChildrenVertical(int i) {
        super.offsetChildrenVertical(i);
        for (int i2 = 0; i2 < this.a; i2++) {
            qx1 qx1Var = this.b[i2];
            int i3 = qx1Var.b;
            if (i3 != Integer.MIN_VALUE) {
                qx1Var.b = i3 + i;
            }
            int i4 = qx1Var.c;
            if (i4 != Integer.MIN_VALUE) {
                qx1Var.c = i4 + i;
            }
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onAdapterChanged(RecyclerView.Adapter adapter, RecyclerView.Adapter adapter2) {
        this.m.q();
        for (int i = 0; i < this.a; i++) {
            this.b[i].b();
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onDetachedFromWindow(RecyclerView recyclerView, RecyclerView.Recycler recycler) {
        super.onDetachedFromWindow(recyclerView, recycler);
        removeCallbacks(this.v);
        for (int i = 0; i < this.a; i++) {
            this.b[i].b();
        }
        recyclerView.requestLayout();
    }

    /* JADX WARN: Code duplicated, block: B:22:0x0031  */
    /* JADX WARN: Code duplicated, block: B:26:0x0038  */
    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final View onFocusSearchFailed(View view, int i, RecyclerView.Recycler recycler, RecyclerView.State state) {
        View viewFindContainingItemView;
        int i2;
        if (getChildCount() == 0 || (viewFindContainingItemView = findContainingItemView(view)) == null) {
            return null;
        }
        x();
        int i3 = this.e;
        if (i != 1) {
            if (i != 2) {
                if (i != 17) {
                    if (i != 33) {
                        if (i == 66 ? i3 == 0 : !(i != 130 || i3 != 1)) {
                            i2 = 1;
                        }
                    } else if (i3 == 1) {
                        i2 = -1;
                    }
                    i2 = Integer.MIN_VALUE;
                } else if (i3 == 0) {
                    i2 = -1;
                } else {
                    i2 = Integer.MIN_VALUE;
                }
            } else if (i3 != 1 && isLayoutRTL()) {
                i2 = -1;
            } else {
                i2 = 1;
            }
        } else if (i3 != 1 && isLayoutRTL()) {
            i2 = 1;
        } else {
            i2 = -1;
        }
        if (i2 == Integer.MIN_VALUE) {
            return null;
        }
        c1 c1Var = (c1) viewFindContainingItemView.getLayoutParams();
        c1Var.getClass();
        qx1 qx1Var = c1Var.e;
        int iL = i2 == 1 ? l() : k();
        z(iL, state);
        y(i2);
        a0 a0Var = this.g;
        a0Var.c = a0Var.d + iL;
        a0Var.b = (int) (this.c.getTotalSpace() * 0.33333334f);
        a0Var.h = true;
        a0Var.a = false;
        f(recycler, a0Var, state);
        this.o = this.i;
        View viewG = qx1Var.g(iL, i2);
        if (viewG != null && viewG != viewFindContainingItemView) {
            return viewG;
        }
        boolean zS = s(i2);
        qx1[] qx1VarArr = this.b;
        int i4 = this.a;
        if (zS) {
            for (int i5 = i4 - 1; i5 >= 0; i5--) {
                View viewG2 = qx1VarArr[i5].g(iL, i2);
                if (viewG2 != null && viewG2 != viewFindContainingItemView) {
                    return viewG2;
                }
            }
        } else {
            for (int i6 = 0; i6 < i4; i6++) {
                View viewG3 = qx1VarArr[i6].g(iL, i2);
                if (viewG3 != null && viewG3 != viewFindContainingItemView) {
                    return viewG3;
                }
            }
        }
        boolean z = (this.h ^ true) == (i2 == -1);
        View viewFindViewByPosition = findViewByPosition(z ? qx1Var.c() : qx1Var.d());
        if (viewFindViewByPosition != null && viewFindViewByPosition != viewFindContainingItemView) {
            return viewFindViewByPosition;
        }
        if (s(i2)) {
            for (int i7 = i4 - 1; i7 >= 0; i7--) {
                if (i7 != qx1Var.e) {
                    View viewFindViewByPosition2 = findViewByPosition(z ? qx1VarArr[i7].c() : qx1VarArr[i7].d());
                    if (viewFindViewByPosition2 != null && viewFindViewByPosition2 != viewFindContainingItemView) {
                        return viewFindViewByPosition2;
                    }
                }
            }
        } else {
            for (int i8 = 0; i8 < i4; i8++) {
                View viewFindViewByPosition3 = findViewByPosition(z ? qx1VarArr[i8].c() : qx1VarArr[i8].d());
                if (viewFindViewByPosition3 != null && viewFindViewByPosition3 != viewFindContainingItemView) {
                    return viewFindViewByPosition3;
                }
            }
        }
        return null;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onInitializeAccessibilityEvent(AccessibilityEvent accessibilityEvent) {
        super.onInitializeAccessibilityEvent(accessibilityEvent);
        if (getChildCount() > 0) {
            View viewH = h(false);
            View viewG = g(false);
            if (viewH == null || viewG == null) {
                return;
            }
            int position = getPosition(viewH);
            int position2 = getPosition(viewG);
            if (position < position2) {
                accessibilityEvent.setFromIndex(position);
                accessibilityEvent.setToIndex(position2);
            } else {
                accessibilityEvent.setFromIndex(position2);
                accessibilityEvent.setToIndex(position);
            }
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onInitializeAccessibilityNodeInfo(RecyclerView.Recycler recycler, RecyclerView.State state, AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        super.onInitializeAccessibilityNodeInfo(recycler, state, accessibilityNodeInfoCompat);
        accessibilityNodeInfoCompat.setClassName("androidx.recyclerview.widget.StaggeredGridLayoutManager");
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onInitializeAccessibilityNodeInfoForItem(RecyclerView.Recycler recycler, RecyclerView.State state, View view, AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        ViewGroup.LayoutParams layoutParams = view.getLayoutParams();
        if (!(layoutParams instanceof c1)) {
            super.onInitializeAccessibilityNodeInfoForItem(view, accessibilityNodeInfoCompat);
            return;
        }
        qx1 qx1Var = ((c1) layoutParams).e;
        if (this.e == 0) {
            accessibilityNodeInfoCompat.setCollectionItemInfo(AccessibilityNodeInfoCompat.CollectionItemInfoCompat.obtain(qx1Var != null ? qx1Var.e : -1, 1, -1, -1, false, false));
        } else {
            accessibilityNodeInfoCompat.setCollectionItemInfo(AccessibilityNodeInfoCompat.CollectionItemInfoCompat.obtain(-1, -1, qx1Var != null ? qx1Var.e : -1, 1, false, false));
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onItemsAdded(RecyclerView recyclerView, int i, int i2) {
        o(i, i2, 1);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onItemsChanged(RecyclerView recyclerView) {
        this.m.q();
        requestLayout();
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onItemsMoved(RecyclerView recyclerView, int i, int i2, int i3) {
        o(i, i2, 8);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onItemsRemoved(RecyclerView recyclerView, int i, int i2) {
        o(i, i2, 2);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onItemsUpdated(RecyclerView recyclerView, int i, int i2, Object obj) {
        o(i, i2, 4);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onLayoutChildren(RecyclerView.Recycler recycler, RecyclerView.State state) {
        r(recycler, state, true);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onLayoutCompleted(RecyclerView.State state) {
        super.onLayoutCompleted(state);
        this.k = -1;
        this.l = Integer.MIN_VALUE;
        this.q = null;
        this.s.a();
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onRestoreInstanceState(Parcelable parcelable) {
        if (parcelable instanceof px1) {
            px1 px1Var = (px1) parcelable;
            this.q = px1Var;
            if (this.k != -1) {
                px1Var.a = -1;
                px1Var.b = -1;
                px1Var.d = null;
                px1Var.c = 0;
                px1Var.e = 0;
                px1Var.f = null;
                px1Var.g = null;
            }
            requestLayout();
        }
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final Parcelable onSaveInstanceState() {
        int iH;
        int startAfterPadding;
        int[] iArr;
        px1 px1Var = this.q;
        if (px1Var != null) {
            px1 px1Var2 = new px1();
            px1Var2.c = px1Var.c;
            px1Var2.a = px1Var.a;
            px1Var2.b = px1Var.b;
            px1Var2.d = px1Var.d;
            px1Var2.e = px1Var.e;
            px1Var2.f = px1Var.f;
            px1Var2.h = px1Var.h;
            px1Var2.i = px1Var.i;
            px1Var2.j = px1Var.j;
            px1Var2.g = px1Var.g;
            return px1Var2;
        }
        px1 px1Var3 = new px1();
        px1Var3.h = this.h;
        px1Var3.i = this.o;
        px1Var3.j = this.p;
        g9 g9Var = this.m;
        if (g9Var == null || (iArr = (int[]) g9Var.b) == null) {
            px1Var3.e = 0;
        } else {
            px1Var3.f = iArr;
            px1Var3.e = iArr.length;
            px1Var3.g = (ArrayList) g9Var.c;
        }
        if (getChildCount() <= 0) {
            px1Var3.a = -1;
            px1Var3.b = -1;
            px1Var3.c = 0;
            return px1Var3;
        }
        px1Var3.a = this.o ? l() : k();
        View viewG = this.i ? g(true) : h(true);
        px1Var3.b = viewG != null ? getPosition(viewG) : -1;
        int i = this.a;
        px1Var3.c = i;
        px1Var3.d = new int[i];
        for (int i2 = 0; i2 < i; i2++) {
            boolean z = this.o;
            OrientationHelper orientationHelper = this.c;
            qx1[] qx1VarArr = this.b;
            if (z) {
                iH = qx1VarArr[i2].f(Integer.MIN_VALUE);
                if (iH != Integer.MIN_VALUE) {
                    startAfterPadding = orientationHelper.getEndAfterPadding();
                    iH -= startAfterPadding;
                }
            } else {
                iH = qx1VarArr[i2].h(Integer.MIN_VALUE);
                if (iH != Integer.MIN_VALUE) {
                    startAfterPadding = orientationHelper.getStartAfterPadding();
                    iH -= startAfterPadding;
                }
            }
            px1Var3.d[i2] = iH;
        }
        return px1Var3;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void onScrollStateChanged(int i) {
        if (i == 0) {
            d();
        }
    }

    /* JADX WARN: Code duplicated, block: B:51:0x00e7  */
    /* JADX WARN: Code duplicated, block: B:52:0x00e9  */
    /* JADX WARN: Code duplicated, block: B:54:0x00ec  */
    /* JADX WARN: Code duplicated, block: B:55:0x00ee  */
    /* JADX WARN: Code duplicated, block: B:68:0x00f1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:74:0x002a A[SYNTHETIC] */
    public final View p() {
        boolean z;
        boolean z2;
        int childCount = getChildCount();
        int i = childCount - 1;
        int i2 = this.a;
        BitSet bitSet = new BitSet(i2);
        bitSet.set(0, i2, true);
        byte b = (this.e == 1 && isLayoutRTL()) ? (byte) 1 : (byte) -1;
        if (this.i) {
            childCount = -1;
        } else {
            i = 0;
        }
        int i3 = i < childCount ? 1 : -1;
        while (i != childCount) {
            View childAt = getChildAt(i);
            c1 c1Var = (c1) childAt.getLayoutParams();
            boolean z3 = bitSet.get(c1Var.e.e);
            OrientationHelper orientationHelper = this.c;
            if (z3) {
                qx1 qx1Var = c1Var.e;
                if (this.i) {
                    int i4 = qx1Var.c;
                    if (i4 == Integer.MIN_VALUE) {
                        qx1Var.a();
                        i4 = qx1Var.c;
                    }
                    if (i4 < orientationHelper.getEndAfterPadding()) {
                        ArrayList arrayList = qx1Var.a;
                        ((c1) ((View) arrayList.get(arrayList.size() - 1)).getLayoutParams()).getClass();
                        return childAt;
                    }
                } else {
                    int i5 = qx1Var.b;
                    ArrayList arrayList2 = qx1Var.a;
                    if (i5 == Integer.MIN_VALUE) {
                        View view = (View) arrayList2.get(0);
                        c1 c1Var2 = (c1) view.getLayoutParams();
                        qx1Var.b = qx1Var.f.c.getDecoratedStart(view);
                        c1Var2.getClass();
                        i5 = qx1Var.b;
                    }
                    if (i5 > orientationHelper.getStartAfterPadding()) {
                        ((c1) ((View) arrayList2.get(0)).getLayoutParams()).getClass();
                        return childAt;
                    }
                }
                bitSet.clear(c1Var.e.e);
            }
            i += i3;
            if (i != childCount) {
                View childAt2 = getChildAt(i);
                if (this.i) {
                    int decoratedEnd = orientationHelper.getDecoratedEnd(childAt);
                    int decoratedEnd2 = orientationHelper.getDecoratedEnd(childAt2);
                    if (decoratedEnd >= decoratedEnd2) {
                        if (decoratedEnd == decoratedEnd2) {
                            if (c1Var.e.e - ((c1) childAt2.getLayoutParams()).e.e < 0) {
                                z = true;
                            } else {
                                z = false;
                            }
                            if (b < 0) {
                                z2 = true;
                            } else {
                                z2 = false;
                            }
                            if (z != z2) {
                            }
                        } else {
                            continue;
                        }
                    }
                    return childAt;
                }
                int decoratedStart = orientationHelper.getDecoratedStart(childAt);
                int decoratedStart2 = orientationHelper.getDecoratedStart(childAt2);
                if (decoratedStart <= decoratedStart2) {
                    if (decoratedStart == decoratedStart2) {
                        if (c1Var.e.e - ((c1) childAt2.getLayoutParams()).e.e < 0) {
                            z = true;
                        } else {
                            z = false;
                        }
                        if (b < 0) {
                            z2 = true;
                        } else {
                            z2 = false;
                        }
                        if (z != z2) {
                        }
                    } else {
                        continue;
                    }
                }
                return childAt;
            }
        }
        return null;
    }

    public final void q(View view, int i, int i2) {
        Rect rect = this.r;
        calculateItemDecorationsForChild(view, rect);
        c1 c1Var = (c1) view.getLayoutParams();
        int iB = B(i, ((ViewGroup.MarginLayoutParams) c1Var).leftMargin + rect.left, ((ViewGroup.MarginLayoutParams) c1Var).rightMargin + rect.right);
        int iB2 = B(i2, ((ViewGroup.MarginLayoutParams) c1Var).topMargin + rect.top, ((ViewGroup.MarginLayoutParams) c1Var).bottomMargin + rect.bottom);
        if (shouldMeasureChild(view, iB, iB2, c1Var)) {
            view.measure(iB, iB2);
        }
    }

    /* JADX WARN: Code duplicated, block: B:107:0x018b  */
    /* JADX WARN: Code duplicated, block: B:108:0x018d  */
    /* JADX WARN: Code duplicated, block: B:123:0x01c2  */
    /* JADX WARN: Code duplicated, block: B:125:0x01d0  */
    /* JADX WARN: Code duplicated, block: B:131:0x01e2  */
    /* JADX WARN: Code duplicated, block: B:133:0x01ed  */
    /* JADX WARN: Code duplicated, block: B:251:0x03e6  */
    /* JADX WARN: Code duplicated, block: B:262:0x01e0 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:266:0x01e0 A[SYNTHETIC] */
    public final void r(RecyclerView.Recycler recycler, RecyclerView.State state, boolean z) {
        int i;
        boolean z2;
        boolean z3;
        px1 px1Var;
        int childCount;
        int i2;
        int position;
        int position2;
        int childCount2;
        boolean z4;
        int i3;
        boolean z5;
        px1 px1Var2 = this.q;
        nx1 nx1Var = this.s;
        if (!(px1Var2 == null && this.k == -1) && state.getItemCount() == 0) {
            removeAndRecycleAllViews(recycler);
            nx1Var.a();
            return;
        }
        boolean z6 = nx1Var.e;
        StaggeredGridLayoutManager staggeredGridLayoutManager = nx1Var.g;
        boolean z7 = (z6 && this.k == -1 && this.q == null) ? false : true;
        qx1[] qx1VarArr = this.b;
        int i4 = this.a;
        g9 g9Var = this.m;
        if (z7) {
            nx1Var.a();
            px1 px1Var3 = this.q;
            OrientationHelper orientationHelper = this.c;
            if (px1Var3 != null) {
                int i5 = px1Var3.c;
                if (i5 > 0) {
                    if (i5 == i4) {
                        for (int i6 = 0; i6 < i4; i6++) {
                            qx1VarArr[i6].b();
                            px1 px1Var4 = this.q;
                            int endAfterPadding = px1Var4.d[i6];
                            if (endAfterPadding != Integer.MIN_VALUE) {
                                endAfterPadding += px1Var4.i ? orientationHelper.getEndAfterPadding() : orientationHelper.getStartAfterPadding();
                            }
                            qx1 qx1Var = qx1VarArr[i6];
                            qx1Var.b = endAfterPadding;
                            qx1Var.c = endAfterPadding;
                        }
                    } else {
                        px1Var3.d = null;
                        px1Var3.c = 0;
                        px1Var3.e = 0;
                        px1Var3.f = null;
                        px1Var3.g = null;
                        px1Var3.a = px1Var3.b;
                    }
                }
                px1 px1Var5 = this.q;
                this.p = px1Var5.j;
                boolean z8 = px1Var5.h;
                assertNotInLayoutOrScroll(null);
                px1 px1Var6 = this.q;
                if (px1Var6 != null && px1Var6.h != z8) {
                    px1Var6.h = z8;
                }
                this.h = z8;
                requestLayout();
                x();
                px1 px1Var7 = this.q;
                int i7 = px1Var7.a;
                if (i7 != -1) {
                    this.k = i7;
                    nx1Var.c = px1Var7.i;
                } else {
                    nx1Var.c = this.i;
                }
                if (px1Var7.e > 1) {
                    g9Var.b = px1Var7.f;
                    g9Var.c = px1Var7.g;
                }
            } else {
                x();
                nx1Var.c = this.i;
            }
            if (state.isPreLayout() || (i3 = this.k) == -1) {
                if (this.o) {
                    int itemCount = state.getItemCount();
                    childCount2 = getChildCount() - 1;
                    while (true) {
                        if (childCount2 < 0) {
                            position2 = 0;
                            break;
                        }
                        position2 = getPosition(getChildAt(childCount2));
                        if (position2 < 0 && position2 < itemCount) {
                            break;
                        } else {
                            childCount2--;
                        }
                    }
                } else {
                    int itemCount2 = state.getItemCount();
                    childCount = getChildCount();
                    i2 = 0;
                    while (true) {
                        if (i2 >= childCount) {
                            position2 = 0;
                            break;
                        }
                        position = getPosition(getChildAt(i2));
                        if (position < 0 && position < itemCount2) {
                            position2 = position;
                            break;
                        }
                        i2++;
                    }
                }
                nx1Var.a = position2;
                nx1Var.b = Integer.MIN_VALUE;
                z4 = true;
            } else if (i3 < 0 || i3 >= state.getItemCount()) {
                this.k = -1;
                this.l = Integer.MIN_VALUE;
                if (this.o) {
                    int itemCount3 = state.getItemCount();
                    childCount2 = getChildCount() - 1;
                    while (true) {
                        if (childCount2 < 0) {
                            position2 = 0;
                            break;
                        } else {
                            position2 = getPosition(getChildAt(childCount2));
                            if (position2 < 0) {
                            }
                            childCount2--;
                        }
                    }
                } else {
                    int itemCount4 = state.getItemCount();
                    childCount = getChildCount();
                    i2 = 0;
                    while (true) {
                        if (i2 >= childCount) {
                            position2 = 0;
                            break;
                        } else {
                            position = getPosition(getChildAt(i2));
                            if (position < 0) {
                            }
                            i2++;
                        }
                    }
                }
                nx1Var.a = position2;
                nx1Var.b = Integer.MIN_VALUE;
                z4 = true;
            } else {
                px1 px1Var8 = this.q;
                if (px1Var8 == null || px1Var8.a == -1 || px1Var8.c < 1) {
                    View viewFindViewByPosition = findViewByPosition(this.k);
                    if (viewFindViewByPosition != null) {
                        nx1Var.a = this.i ? l() : k();
                        if (this.l != Integer.MIN_VALUE) {
                            if (nx1Var.c) {
                                nx1Var.b = (orientationHelper.getEndAfterPadding() - this.l) - orientationHelper.getDecoratedEnd(viewFindViewByPosition);
                            } else {
                                nx1Var.b = (orientationHelper.getStartAfterPadding() + this.l) - orientationHelper.getDecoratedStart(viewFindViewByPosition);
                            }
                        } else if (orientationHelper.getDecoratedMeasurement(viewFindViewByPosition) > orientationHelper.getTotalSpace()) {
                            nx1Var.b = nx1Var.c ? orientationHelper.getEndAfterPadding() : orientationHelper.getStartAfterPadding();
                        } else {
                            int decoratedStart = orientationHelper.getDecoratedStart(viewFindViewByPosition) - orientationHelper.getStartAfterPadding();
                            if (decoratedStart < 0) {
                                nx1Var.b = -decoratedStart;
                            } else {
                                int endAfterPadding2 = orientationHelper.getEndAfterPadding() - orientationHelper.getDecoratedEnd(viewFindViewByPosition);
                                if (endAfterPadding2 < 0) {
                                    nx1Var.b = endAfterPadding2;
                                } else {
                                    nx1Var.b = Integer.MIN_VALUE;
                                }
                            }
                        }
                    } else {
                        int i8 = this.k;
                        nx1Var.a = i8;
                        int i9 = this.l;
                        if (i9 == Integer.MIN_VALUE) {
                            if (getChildCount() != 0) {
                                if ((i8 < k()) != this.i) {
                                    z5 = false;
                                } else {
                                    z5 = true;
                                }
                            } else if (this.i) {
                                z5 = true;
                            } else {
                                z5 = false;
                            }
                            nx1Var.c = z5;
                            OrientationHelper orientationHelper2 = staggeredGridLayoutManager.c;
                            nx1Var.b = z5 ? orientationHelper2.getEndAfterPadding() : orientationHelper2.getStartAfterPadding();
                        } else {
                            boolean z9 = nx1Var.c;
                            OrientationHelper orientationHelper3 = staggeredGridLayoutManager.c;
                            if (z9) {
                                nx1Var.b = orientationHelper3.getEndAfterPadding() - i9;
                            } else {
                                nx1Var.b = orientationHelper3.getStartAfterPadding() + i9;
                            }
                        }
                        z4 = true;
                        nx1Var.d = true;
                    }
                } else {
                    nx1Var.b = Integer.MIN_VALUE;
                    nx1Var.a = this.k;
                }
                z4 = true;
            }
            nx1Var.e = z4;
        }
        if (this.q == null && this.k == -1 && !(nx1Var.c == this.o && isLayoutRTL() == this.p)) {
            g9Var.q();
            i = 1;
            nx1Var.d = true;
        } else {
            i = 1;
        }
        if (getChildCount() > 0 && ((px1Var = this.q) == null || px1Var.c < i)) {
            if (nx1Var.d) {
                for (int i10 = 0; i10 < i4; i10++) {
                    qx1VarArr[i10].b();
                    int i11 = nx1Var.b;
                    if (i11 != Integer.MIN_VALUE) {
                        qx1 qx1Var2 = qx1VarArr[i10];
                        qx1Var2.b = i11;
                        qx1Var2.c = i11;
                    }
                }
            } else if (z7 || nx1Var.f == null) {
                for (int i12 = 0; i12 < i4; i12++) {
                    qx1 qx1Var3 = qx1VarArr[i12];
                    boolean z10 = this.i;
                    int i13 = nx1Var.b;
                    StaggeredGridLayoutManager staggeredGridLayoutManager2 = qx1Var3.f;
                    int iF = z10 ? qx1Var3.f(Integer.MIN_VALUE) : qx1Var3.h(Integer.MIN_VALUE);
                    qx1Var3.b();
                    if (iF != Integer.MIN_VALUE && ((!z10 || iF >= staggeredGridLayoutManager2.c.getEndAfterPadding()) && (z10 || iF <= staggeredGridLayoutManager2.c.getStartAfterPadding()))) {
                        if (i13 != Integer.MIN_VALUE) {
                            iF += i13;
                        }
                        qx1Var3.c = iF;
                        qx1Var3.b = iF;
                    }
                }
                int length = qx1VarArr.length;
                int[] iArr = nx1Var.f;
                if (iArr == null || iArr.length < length) {
                    nx1Var.f = new int[staggeredGridLayoutManager.b.length];
                }
                for (int i14 = 0; i14 < length; i14++) {
                    nx1Var.f[i14] = qx1VarArr[i14].h(Integer.MIN_VALUE);
                }
            } else {
                for (int i15 = 0; i15 < i4; i15++) {
                    qx1 qx1Var4 = qx1VarArr[i15];
                    qx1Var4.b();
                    int i16 = nx1Var.f[i15];
                    qx1Var4.b = i16;
                    qx1Var4.c = i16;
                }
            }
        }
        detachAndScrapAttachedViews(recycler);
        a0 a0Var = this.g;
        a0Var.a = false;
        OrientationHelper orientationHelper4 = this.d;
        int totalSpace = orientationHelper4.getTotalSpace();
        this.f = totalSpace / i4;
        View.MeasureSpec.makeMeasureSpec(totalSpace, orientationHelper4.getMode());
        z(nx1Var.a, state);
        if (nx1Var.c) {
            y(-1);
            f(recycler, a0Var, state);
            y(1);
            a0Var.c = nx1Var.a + a0Var.d;
            f(recycler, a0Var, state);
        } else {
            y(1);
            f(recycler, a0Var, state);
            y(-1);
            a0Var.c = nx1Var.a + a0Var.d;
            f(recycler, a0Var, state);
        }
        if (orientationHelper4.getMode() != 1073741824) {
            int childCount3 = getChildCount();
            float fMax = qf.HUE_RED;
            for (int i17 = 0; i17 < childCount3; i17++) {
                View childAt = getChildAt(i17);
                float decoratedMeasurement = orientationHelper4.getDecoratedMeasurement(childAt);
                if (decoratedMeasurement >= fMax) {
                    ((c1) childAt.getLayoutParams()).getClass();
                    fMax = Math.max(fMax, decoratedMeasurement);
                }
            }
            int i18 = this.f;
            int iRound = Math.round(fMax * i4);
            if (orientationHelper4.getMode() == Integer.MIN_VALUE) {
                iRound = Math.min(iRound, orientationHelper4.getTotalSpace());
            }
            this.f = iRound / i4;
            View.MeasureSpec.makeMeasureSpec(iRound, orientationHelper4.getMode());
            if (this.f != i18) {
                for (int i19 = 0; i19 < childCount3; i19++) {
                    View childAt2 = getChildAt(i19);
                    c1 c1Var = (c1) childAt2.getLayoutParams();
                    c1Var.getClass();
                    boolean zIsLayoutRTL = isLayoutRTL();
                    int i20 = this.e;
                    if (zIsLayoutRTL && i20 == 1) {
                        int i21 = -((i4 - 1) - c1Var.e.e);
                        childAt2.offsetLeftAndRight((this.f * i21) - (i21 * i18));
                    } else {
                        int i22 = c1Var.e.e;
                        int i23 = this.f * i22;
                        int i24 = i22 * i18;
                        if (i20 == 1) {
                            childAt2.offsetLeftAndRight(i23 - i24);
                        } else {
                            childAt2.offsetTopAndBottom(i23 - i24);
                        }
                    }
                }
            }
        }
        if (getChildCount() <= 0) {
            z2 = true;
        } else if (this.i) {
            z2 = true;
            i(recycler, state, true);
            j(recycler, state, false);
        } else {
            z2 = true;
            j(recycler, state, true);
            i(recycler, state, false);
        }
        if (!z || state.isPreLayout() || this.n == 0 || getChildCount() <= 0 || p() == null) {
            z3 = false;
        } else {
            removeCallbacks(this.v);
            if (d()) {
                z3 = z2;
            } else {
                z3 = false;
            }
        }
        if (state.isPreLayout()) {
            nx1Var.a();
        }
        this.o = nx1Var.c;
        this.p = isLayoutRTL();
        if (z3) {
            nx1Var.a();
            r(recycler, state, false);
        }
    }

    public final boolean s(int i) {
        if (this.e == 0) {
            return (i == -1) != this.i;
        }
        return ((i == -1) == this.i) == isLayoutRTL();
    }

    public final int scrollBy(int i, RecyclerView.Recycler recycler, RecyclerView.State state) {
        if (getChildCount() == 0 || i == 0) {
            return 0;
        }
        t(i, state);
        a0 a0Var = this.g;
        int iF = f(recycler, a0Var, state);
        if (a0Var.b >= iF) {
            i = i < 0 ? -iF : iF;
        }
        this.c.offsetChildren(-i);
        this.o = this.i;
        a0Var.b = 0;
        u(recycler, a0Var);
        return i;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final int scrollHorizontallyBy(int i, RecyclerView.Recycler recycler, RecyclerView.State state) {
        return scrollBy(i, recycler, state);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void scrollToPosition(int i) {
        px1 px1Var = this.q;
        if (px1Var != null && px1Var.a != i) {
            px1Var.d = null;
            px1Var.c = 0;
            px1Var.a = -1;
            px1Var.b = -1;
        }
        this.k = i;
        this.l = Integer.MIN_VALUE;
        requestLayout();
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final int scrollVerticallyBy(int i, RecyclerView.Recycler recycler, RecyclerView.State state) {
        return scrollBy(i, recycler, state);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void setMeasuredDimension(Rect rect, int i, int i2) {
        int iChooseSize;
        int iChooseSize2;
        int paddingRight = getPaddingRight() + getPaddingLeft();
        int paddingBottom = getPaddingBottom() + getPaddingTop();
        if (this.e == 1) {
            iChooseSize2 = RecyclerView.LayoutManager.chooseSize(i2, rect.height() + paddingBottom, getMinimumHeight());
            iChooseSize = RecyclerView.LayoutManager.chooseSize(i, (this.f * this.a) + paddingRight, getMinimumWidth());
        } else {
            iChooseSize = RecyclerView.LayoutManager.chooseSize(i, rect.width() + paddingRight, getMinimumWidth());
            iChooseSize2 = RecyclerView.LayoutManager.chooseSize(i2, (this.f * this.a) + paddingBottom, getMinimumHeight());
        }
        setMeasuredDimension(iChooseSize, iChooseSize2);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final void smoothScrollToPosition(RecyclerView recyclerView, RecyclerView.State state, int i) {
        LinearSmoothScroller linearSmoothScroller = new LinearSmoothScroller(recyclerView.getContext());
        linearSmoothScroller.setTargetPosition(i);
        startSmoothScroll(linearSmoothScroller);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final boolean supportsPredictiveItemAnimations() {
        return this.q == null;
    }

    public final void t(int i, RecyclerView.State state) {
        int iK;
        int i2;
        if (i > 0) {
            iK = l();
            i2 = 1;
        } else {
            iK = k();
            i2 = -1;
        }
        a0 a0Var = this.g;
        a0Var.a = true;
        z(iK, state);
        y(i2);
        a0Var.c = iK + a0Var.d;
        a0Var.b = Math.abs(i);
    }

    public final void u(RecyclerView.Recycler recycler, a0 a0Var) {
        if (!a0Var.a || a0Var.i) {
            return;
        }
        int i = a0Var.b;
        int i2 = a0Var.e;
        if (i == 0) {
            if (i2 == -1) {
                v(a0Var.g, recycler);
                return;
            } else {
                w(a0Var.f, recycler);
                return;
            }
        }
        int i3 = this.a;
        qx1[] qx1VarArr = this.b;
        int i4 = 1;
        if (i2 == -1) {
            int i5 = a0Var.f;
            int iH = qx1VarArr[0].h(i5);
            while (i4 < i3) {
                int iH2 = qx1VarArr[i4].h(i5);
                if (iH2 > iH) {
                    iH = iH2;
                }
                i4++;
            }
            int i6 = i5 - iH;
            int iMin = a0Var.g;
            if (i6 >= 0) {
                iMin -= Math.min(i6, a0Var.b);
            }
            v(iMin, recycler);
            return;
        }
        int i7 = a0Var.g;
        int iF = qx1VarArr[0].f(i7);
        while (i4 < i3) {
            int iF2 = qx1VarArr[i4].f(i7);
            if (iF2 < iF) {
                iF = iF2;
            }
            i4++;
        }
        int i8 = iF - a0Var.g;
        int iMin2 = a0Var.f;
        if (i8 >= 0) {
            iMin2 += Math.min(i8, a0Var.b);
        }
        w(iMin2, recycler);
    }

    public final void v(int i, RecyclerView.Recycler recycler) {
        for (int childCount = getChildCount() - 1; childCount >= 0; childCount--) {
            View childAt = getChildAt(childCount);
            OrientationHelper orientationHelper = this.c;
            if (orientationHelper.getDecoratedStart(childAt) < i || orientationHelper.getTransformedStartWithDecoration(childAt) < i) {
                return;
            }
            c1 c1Var = (c1) childAt.getLayoutParams();
            c1Var.getClass();
            if (c1Var.e.a.size() == 1) {
                return;
            }
            qx1 qx1Var = c1Var.e;
            ArrayList arrayList = qx1Var.a;
            int size = arrayList.size();
            View view = (View) arrayList.remove(size - 1);
            c1 c1Var2 = (c1) view.getLayoutParams();
            c1Var2.e = null;
            if (c1Var2.isItemRemoved() || c1Var2.isItemChanged()) {
                qx1Var.d -= qx1Var.f.c.getDecoratedMeasurement(view);
            }
            if (size == 1) {
                qx1Var.b = Integer.MIN_VALUE;
            }
            qx1Var.c = Integer.MIN_VALUE;
            removeAndRecycleView(childAt, recycler);
        }
    }

    public final void w(int i, RecyclerView.Recycler recycler) {
        while (getChildCount() > 0) {
            View childAt = getChildAt(0);
            OrientationHelper orientationHelper = this.c;
            if (orientationHelper.getDecoratedEnd(childAt) > i || orientationHelper.getTransformedEndWithDecoration(childAt) > i) {
                return;
            }
            c1 c1Var = (c1) childAt.getLayoutParams();
            c1Var.getClass();
            if (c1Var.e.a.size() == 1) {
                return;
            }
            qx1 qx1Var = c1Var.e;
            ArrayList arrayList = qx1Var.a;
            View view = (View) arrayList.remove(0);
            c1 c1Var2 = (c1) view.getLayoutParams();
            c1Var2.e = null;
            if (arrayList.size() == 0) {
                qx1Var.c = Integer.MIN_VALUE;
            }
            if (c1Var2.isItemRemoved() || c1Var2.isItemChanged()) {
                qx1Var.d -= qx1Var.f.c.getDecoratedMeasurement(view);
            }
            qx1Var.b = Integer.MIN_VALUE;
            removeAndRecycleView(childAt, recycler);
        }
    }

    public final void x() {
        if (this.e == 1 || !isLayoutRTL()) {
            this.i = this.h;
        } else {
            this.i = !this.h;
        }
    }

    public final void y(int i) {
        a0 a0Var = this.g;
        a0Var.e = i;
        a0Var.d = this.i != (i == -1) ? -1 : 1;
    }

    public final void z(int i, RecyclerView.State state) {
        int totalSpace;
        int totalSpace2;
        int targetScrollPosition;
        a0 a0Var = this.g;
        boolean z = false;
        a0Var.b = 0;
        a0Var.c = i;
        if (!isSmoothScrolling() || (targetScrollPosition = state.getTargetScrollPosition()) == -1) {
            totalSpace = 0;
            totalSpace2 = 0;
        } else {
            boolean z2 = this.i;
            boolean z3 = targetScrollPosition < i;
            OrientationHelper orientationHelper = this.c;
            if (z2 == z3) {
                totalSpace = orientationHelper.getTotalSpace();
                totalSpace2 = 0;
            } else {
                totalSpace2 = orientationHelper.getTotalSpace();
                totalSpace = 0;
            }
        }
        if (getClipToPadding()) {
            a0Var.f = this.c.getStartAfterPadding() - totalSpace2;
            a0Var.g = this.c.getEndAfterPadding() + totalSpace;
        } else {
            a0Var.g = this.c.getEnd() + totalSpace;
            a0Var.f = -totalSpace2;
        }
        a0Var.h = false;
        a0Var.a = true;
        if (this.c.getMode() == 0 && this.c.getEnd() == 0) {
            z = true;
        }
        a0Var.i = z;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.LayoutManager
    public final RecyclerView.LayoutParams generateLayoutParams(Context context, AttributeSet attributeSet) {
        return new c1(context, attributeSet);
    }
}
