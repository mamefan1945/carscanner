package androidx.viewpager2.widget;

import android.view.View;
import android.view.ViewGroup;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;
import defpackage.b2;
import defpackage.dd2;
import defpackage.hr1;
import defpackage.my1;
import defpackage.qf;
import defpackage.u6;
import defpackage.v6;
import java.lang.reflect.Array;
import java.util.Arrays;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends RecyclerView.OnScrollListener {
    public a a;
    public final ViewPager2 b;
    public final dd2 c;
    public final LinearLayoutManager d;
    public int e;
    public byte f;
    public final hr1 g;
    public int h;
    public int i;
    public boolean j;
    public boolean k;
    public boolean l;
    public boolean m;

    public c(ViewPager2 viewPager2) {
        this.b = viewPager2;
        dd2 dd2Var = viewPager2.j;
        this.c = dd2Var;
        this.d = (LinearLayoutManager) dd2Var.getLayoutManager();
        this.g = new hr1();
        c();
    }

    public final void a(int i) {
        a aVar = this.a;
        if (aVar != null) {
            aVar.onPageSelected(i);
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void b(int i) {
        if ((this.e == 3 && this.f == 0) || this.f == i) {
            return;
        }
        this.f = i;
        a aVar = this.a;
        if (aVar != null) {
            aVar.onPageScrollStateChanged(i);
        }
    }

    public final void c() {
        this.e = 0;
        this.f = (byte) 0;
        hr1 hr1Var = this.g;
        hr1Var.a = -1;
        hr1Var.b = qf.HUE_RED;
        hr1Var.c = 0;
        this.h = -1;
        this.i = -1;
        this.j = false;
        this.k = false;
        this.m = false;
        this.l = false;
    }

    public final void d(boolean z) {
        this.m = z;
        this.e = z ? 4 : 1;
        int i = this.i;
        if (i != -1) {
            this.h = i;
            this.i = -1;
        } else if (this.h == -1) {
            this.h = this.d.findFirstVisibleItemPosition();
        }
        b(1);
    }

    /* JADX WARN: Code duplicated, block: B:61:0x011c  */
    /* JADX WARN: Code duplicated, block: B:65:0x0128  */
    /* JADX WARN: Code duplicated, block: B:67:0x0132 A[LOOP:2: B:64:0x0126->B:67:0x0132, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:82:0x0135 A[SYNTHETIC] */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$PrimitiveArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    public final void e() {
        int top;
        int childCount;
        int top2;
        int i;
        int bottom;
        int i2;
        LinearLayoutManager linearLayoutManager = this.d;
        int iFindFirstVisibleItemPosition = linearLayoutManager.findFirstVisibleItemPosition();
        hr1 hr1Var = this.g;
        hr1Var.a = iFindFirstVisibleItemPosition;
        byte b = 0;
        float f = qf.HUE_RED;
        if (iFindFirstVisibleItemPosition == -1) {
            hr1Var.a = -1;
            hr1Var.b = qf.HUE_RED;
            hr1Var.c = 0;
            return;
        }
        View viewFindViewByPosition = linearLayoutManager.findViewByPosition(iFindFirstVisibleItemPosition);
        if (viewFindViewByPosition == null) {
            hr1Var.a = -1;
            hr1Var.b = qf.HUE_RED;
            hr1Var.c = 0;
            return;
        }
        int leftDecorationWidth = linearLayoutManager.getLeftDecorationWidth(viewFindViewByPosition);
        int rightDecorationWidth = linearLayoutManager.getRightDecorationWidth(viewFindViewByPosition);
        int topDecorationHeight = linearLayoutManager.getTopDecorationHeight(viewFindViewByPosition);
        int bottomDecorationHeight = linearLayoutManager.getBottomDecorationHeight(viewFindViewByPosition);
        ViewGroup.LayoutParams layoutParams = viewFindViewByPosition.getLayoutParams();
        if (layoutParams instanceof ViewGroup.MarginLayoutParams) {
            ViewGroup.MarginLayoutParams marginLayoutParams = (ViewGroup.MarginLayoutParams) layoutParams;
            leftDecorationWidth += marginLayoutParams.leftMargin;
            rightDecorationWidth += marginLayoutParams.rightMargin;
            topDecorationHeight += marginLayoutParams.topMargin;
            bottomDecorationHeight += marginLayoutParams.bottomMargin;
        }
        int height = viewFindViewByPosition.getHeight() + topDecorationHeight + bottomDecorationHeight;
        int width = viewFindViewByPosition.getWidth() + leftDecorationWidth + rightDecorationWidth;
        int orientation = linearLayoutManager.getOrientation();
        dd2 dd2Var = this.c;
        if (orientation == 0) {
            top = (viewFindViewByPosition.getLeft() - leftDecorationWidth) - dd2Var.getPaddingLeft();
            if (this.b.g.getLayoutDirection() == 1) {
                top = -top;
            }
            height = width;
        } else {
            top = (viewFindViewByPosition.getTop() - topDecorationHeight) - dd2Var.getPaddingTop();
        }
        int i3 = -top;
        hr1Var.c = i3;
        if (i3 >= 0) {
            if (height != 0) {
                f = i3 / height;
            }
            hr1Var.b = f;
            return;
        }
        int childCount2 = linearLayoutManager.getChildCount();
        if (childCount2 != 0) {
            byte b2 = linearLayoutManager.getOrientation() == 0;
            int[][] iArr = (int[][]) Array.newInstance((Class<?>) Integer.TYPE, childCount2, 2);
            for (int i4 = 0; i4 < childCount2; i4++) {
                View childAt = linearLayoutManager.getChildAt(i4);
                if (childAt == null) {
                    my1.k("null view contained in the view hierarchy");
                    return;
                }
                ViewGroup.LayoutParams layoutParams2 = childAt.getLayoutParams();
                ViewGroup.MarginLayoutParams marginLayoutParams2 = layoutParams2 instanceof ViewGroup.MarginLayoutParams ? (ViewGroup.MarginLayoutParams) layoutParams2 : v6.a;
                int[] iArr2 = iArr[i4];
                if (b2 == true) {
                    top2 = childAt.getLeft();
                    i = marginLayoutParams2.leftMargin;
                } else {
                    top2 = childAt.getTop();
                    i = marginLayoutParams2.topMargin;
                }
                iArr2[0] = top2 - i;
                int[] iArr3 = iArr[i4];
                if (b2 == true) {
                    bottom = childAt.getRight();
                    i2 = marginLayoutParams2.rightMargin;
                } else {
                    bottom = childAt.getBottom();
                    i2 = marginLayoutParams2.bottomMargin;
                }
                iArr3[1] = bottom + i2;
            }
            Arrays.sort(iArr, new u6(b == true ? 1 : 0));
            int i5 = 1;
            while (true) {
                if (i5 >= childCount2) {
                    int[] iArr4 = iArr[0];
                    int i6 = iArr4[1];
                    int i7 = iArr4[0];
                    int i8 = i6 - i7;
                    if (i7 <= 0 && iArr[childCount2 - 1][1] >= i8) {
                        if (linearLayoutManager.getChildCount() <= 1) {
                        }
                    }
                } else if (iArr[i5 - 1][1] == iArr[i5][0]) {
                    i5++;
                }
                childCount = linearLayoutManager.getChildCount();
                for (int i9 = 0; i9 < childCount; i9++) {
                    if (!v6.a(linearLayoutManager.getChildAt(i9))) {
                        my1.k("Page(s) contain a ViewGroup with a LayoutTransition (or animateLayoutChanges=\"true\"), which interferes with the scrolling animation. Make sure to call getLayoutTransition().setAnimateParentHierarchy(false) on all ViewGroups with a LayoutTransition before an animation is started.");
                        return;
                    }
                }
            }
        } else if (linearLayoutManager.getChildCount() <= 1) {
            childCount = linearLayoutManager.getChildCount();
            while (i9 < childCount) {
                if (!v6.a(linearLayoutManager.getChildAt(i9))) {
                    my1.k("Page(s) contain a ViewGroup with a LayoutTransition (or animateLayoutChanges=\"true\"), which interferes with the scrolling animation. Make sure to call getLayoutTransition().setAnimateParentHierarchy(false) on all ViewGroups with a LayoutTransition before an animation is started.");
                    return;
                }
            }
        }
        Locale locale = Locale.US;
        my1.k(b2.j(hr1Var.c, "Page can only be offset by a positive amount, not by "));
    }

    @Override // androidx.recyclerview.widget.RecyclerView.OnScrollListener
    public final void onScrollStateChanged(RecyclerView recyclerView, int i) {
        a aVar;
        int i2 = this.e;
        if (!(i2 == 1 && this.f == 1) && i == 1) {
            d(false);
            return;
        }
        if ((i2 == 1 || i2 == 4) && i == 2) {
            if (this.k) {
                b(2);
                this.j = true;
                return;
            }
            return;
        }
        hr1 hr1Var = this.g;
        if ((i2 == 1 || i2 == 4) && i == 0) {
            e();
            if (!this.k) {
                int i3 = hr1Var.a;
                if (i3 != -1 && (aVar = this.a) != null) {
                    aVar.onPageScrolled(i3, qf.HUE_RED, 0);
                }
            } else if (hr1Var.c == 0) {
                int i4 = this.h;
                int i5 = hr1Var.a;
                if (i4 != i5) {
                    a(i5);
                }
            }
            b(0);
            c();
        }
        if (this.e == 2 && i == 0 && this.l) {
            e();
            if (hr1Var.c == 0) {
                int i6 = this.i;
                int i7 = hr1Var.a;
                if (i6 != i7) {
                    if (i7 == -1) {
                        i7 = 0;
                    }
                    a(i7);
                }
                b(0);
                c();
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:15:0x0028  */
    /* JADX WARN: Code duplicated, block: B:17:0x002c  */
    @Override // androidx.recyclerview.widget.RecyclerView.OnScrollListener
    public final void onScrolled(RecyclerView recyclerView, int i, int i2) {
        int i3;
        this.k = true;
        e();
        boolean z = this.j;
        hr1 hr1Var = this.g;
        if (z) {
            this.j = false;
            if (i2 <= 0) {
                if (i2 == 0) {
                    if ((i < 0) == (this.b.g.getLayoutDirection() == 1)) {
                        if (hr1Var.c != 0) {
                            i3 = hr1Var.a + 1;
                        }
                    }
                }
                i3 = hr1Var.a;
            } else if (hr1Var.c != 0) {
                i3 = hr1Var.a + 1;
            } else {
                i3 = hr1Var.a;
            }
            this.i = i3;
            if (this.h != i3) {
                a(i3);
            }
        } else if (this.e == 0) {
            int i4 = hr1Var.a;
            if (i4 == -1) {
                i4 = 0;
            }
            a(i4);
        }
        int i5 = hr1Var.a;
        if (i5 == -1) {
            i5 = 0;
        }
        float f = hr1Var.b;
        int i6 = hr1Var.c;
        a aVar = this.a;
        if (aVar != null) {
            aVar.onPageScrolled(i5, f, i6);
        }
        int i7 = hr1Var.a;
        int i8 = this.i;
        if ((i7 == i8 || i8 == -1) && hr1Var.c == 0 && this.f != 1) {
            b(0);
            c();
        }
    }
}
