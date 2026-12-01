package androidx.appcompat.view.menu;

import android.R;
import android.content.Context;
import android.content.res.Resources;
import android.graphics.Rect;
import android.os.Build;
import android.os.Handler;
import android.os.Parcelable;
import android.util.Log;
import android.view.Gravity;
import android.view.KeyEvent;
import android.view.LayoutInflater;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewTreeObserver;
import android.widget.FrameLayout;
import android.widget.HeaderViewListAdapter;
import android.widget.ListAdapter;
import android.widget.ListView;
import android.widget.PopupWindow;
import android.widget.TextView;
import defpackage.b01;
import defpackage.bg1;
import defpackage.c01;
import defpackage.e01;
import defpackage.f9;
import defpackage.gv0;
import defpackage.ih1;
import defpackage.l10;
import defpackage.m9;
import defpackage.mk;
import defpackage.nz0;
import defpackage.ok;
import defpackage.zz0;
import java.lang.reflect.Method;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends zz0 implements View.OnKeyListener, PopupWindow.OnDismissListener {
    public static final int A = ih1.abc_cascading_menu_item_layout;
    public final Context b;
    public final int c;
    public final int d;
    public final boolean e;
    public final Handler f;
    public View n;
    public View o;
    public int p;
    public boolean q;
    public boolean r;
    public int s;
    public int t;
    public boolean v;
    public MenuPresenter.Callback w;
    public ViewTreeObserver x;
    public PopupWindow.OnDismissListener y;
    public boolean z;
    public final ArrayList g = new ArrayList();
    public final ArrayList h = new ArrayList();
    public final m9 i = new m9(this, 2);
    public final mk j = new mk(this, 0);
    public final gv0 k = new gv0((Object) this, (byte) 10);
    public int l = 0;
    public int m = 0;
    public boolean u = false;

    public b(Context context, View view, int i, boolean z) {
        this.b = context;
        this.n = view;
        this.d = i;
        this.e = z;
        this.p = view.getLayoutDirection() != 1 ? (byte) 1 : (byte) 0;
        Resources resources = context.getResources();
        this.c = Math.max(resources.getDisplayMetrics().widthPixels / 2, resources.getDimensionPixelSize(bg1.abc_config_prefDialogWidth));
        this.f = new Handler();
    }

    @Override // defpackage.pu1
    public final boolean a() {
        ArrayList arrayList = this.h;
        return arrayList.size() > 0 && ((ok) arrayList.get(0)).window.z.isShowing();
    }

    @Override // defpackage.pu1
    public final void b() {
        if (a()) {
            return;
        }
        ArrayList arrayList = this.g;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            m((MenuBuilder) obj);
        }
        arrayList.clear();
        View view = this.n;
        this.o = view;
        if (view != null) {
            boolean z = this.x == null;
            ViewTreeObserver viewTreeObserver = view.getViewTreeObserver();
            this.x = viewTreeObserver;
            if (z) {
                viewTreeObserver.addOnGlobalLayoutListener(this.i);
            }
            this.o.addOnAttachStateChangeListener(this.j);
        }
    }

    @Override // defpackage.zz0
    public final void c(MenuBuilder menuBuilder) {
        menuBuilder.addMenuPresenter(this, this.b);
        if (a()) {
            m(menuBuilder);
        } else {
            this.g.add(menuBuilder);
        }
    }

    @Override // defpackage.pu1
    public final void dismiss() {
        ArrayList arrayList = this.h;
        int size = arrayList.size();
        if (size > 0) {
            ok[] okVarArr = (ok[]) arrayList.toArray(new ok[size]);
            for (int i = size - 1; i >= 0; i--) {
                ok okVar = okVarArr[i];
                if (okVar.window.z.isShowing()) {
                    okVar.window.dismiss();
                }
            }
        }
    }

    @Override // defpackage.zz0
    public final void e(View view) {
        if (this.n != view) {
            this.n = view;
            this.m = Gravity.getAbsoluteGravity(this.l, view.getLayoutDirection());
        }
    }

    @Override // defpackage.zz0
    public final void f(boolean z) {
        this.u = z;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final boolean flagActionItems() {
        return false;
    }

    @Override // defpackage.zz0
    public final void g(int i) {
        if (this.l != i) {
            this.l = i;
            this.m = Gravity.getAbsoluteGravity(i, this.n.getLayoutDirection());
        }
    }

    @Override // defpackage.pu1
    public final ListView h() {
        ArrayList arrayList = this.h;
        if (arrayList.isEmpty()) {
            return null;
        }
        return ((ok) arrayList.get(arrayList.size() - 1)).window.c;
    }

    @Override // defpackage.zz0
    public final void i(int i) {
        this.q = true;
        this.s = i;
    }

    @Override // defpackage.zz0
    public final void j(PopupWindow.OnDismissListener onDismissListener) {
        this.y = onDismissListener;
    }

    @Override // defpackage.zz0
    public final void k(boolean z) {
        this.v = z;
    }

    @Override // defpackage.zz0
    public final void l(int i) {
        this.r = true;
        this.t = i;
    }

    /* JADX WARN: Code duplicated, block: B:69:0x0163  */
    /* JADX WARN: Multi-variable type inference failed */
    public final void m(MenuBuilder menuBuilder) {
        boolean z;
        char c;
        View childAt;
        ok okVar;
        int i;
        int i2;
        int i3;
        int width;
        MenuItem item;
        nz0 nz0Var;
        int headersCount;
        int firstVisiblePosition;
        Context context = this.b;
        LayoutInflater layoutInflaterFrom = LayoutInflater.from(context);
        nz0 nz0Var2 = new nz0(menuBuilder, layoutInflaterFrom, this.e, A);
        if (!a() && this.u) {
            nz0Var2.c = true;
        } else if (a()) {
            int size = menuBuilder.size();
            int i4 = 0;
            while (true) {
                if (i4 >= size) {
                    z = false;
                    break;
                }
                MenuItem item2 = menuBuilder.getItem(i4);
                if (item2.isVisible() && item2.getIcon() != null) {
                    z = true;
                    break;
                }
                i4++;
            }
            nz0Var2.c = z;
        }
        int iD = zz0.d(nz0Var2, context, this.c);
        e01 e01Var = new e01(context, null, this.d, 0);
        e01Var.D = this.k;
        e01Var.p = this;
        f9 f9Var = e01Var.z;
        f9Var.setOnDismissListener(this);
        e01Var.o = this.n;
        e01Var.l = this.m;
        e01Var.y = true;
        f9Var.setFocusable(true);
        f9Var.setInputMethodMode(2);
        e01Var.o(nz0Var2);
        e01Var.q(iD);
        e01Var.l = this.m;
        ArrayList arrayList = this.h;
        if (arrayList.size() > 0) {
            okVar = (ok) arrayList.get(arrayList.size() - 1);
            MenuBuilder menuBuilder2 = okVar.menu;
            int size2 = menuBuilder2.size();
            int i5 = 0;
            while (true) {
                if (i5 >= size2) {
                    item = null;
                    break;
                }
                item = menuBuilder2.getItem(i5);
                if (item.hasSubMenu() && menuBuilder == item.getSubMenu()) {
                    break;
                } else {
                    i5++;
                }
            }
            if (item == null) {
                c = 0;
                childAt = null;
            } else {
                l10 l10Var = okVar.window.c;
                ListAdapter adapter = l10Var.getAdapter();
                if (adapter instanceof HeaderViewListAdapter) {
                    HeaderViewListAdapter headerViewListAdapter = (HeaderViewListAdapter) adapter;
                    headersCount = headerViewListAdapter.getHeadersCount();
                    nz0Var = (nz0) headerViewListAdapter.getWrappedAdapter();
                } else {
                    nz0Var = (nz0) adapter;
                    headersCount = 0;
                }
                int count = nz0Var.getCount();
                int i6 = 0;
                c = 0;
                while (true) {
                    if (i6 >= count) {
                        i6 = -1;
                        break;
                    } else if (item == nz0Var.getItem(i6)) {
                        break;
                    } else {
                        i6++;
                    }
                }
                childAt = (i6 != -1 && (firstVisiblePosition = (i6 + headersCount) - l10Var.getFirstVisiblePosition()) >= 0 && firstVisiblePosition < l10Var.getChildCount()) ? l10Var.getChildAt(firstVisiblePosition) : null;
            }
        } else {
            c = 0;
            childAt = null;
            okVar = null;
        }
        if (childAt != null) {
            if (Build.VERSION.SDK_INT <= 28) {
                Method method = e01.E;
                if (method != null) {
                    try {
                        Object[] objArr = new Object[1];
                        objArr[c] = Boolean.FALSE;
                        method.invoke(f9Var, objArr);
                    } catch (Exception unused) {
                        Log.i("MenuPopupWindow", "Could not invoke setTouchModal() on PopupWindow. Oh well.");
                    }
                }
            } else {
                c01.a(f9Var, c);
            }
            b01.a(f9Var, null);
            l10 l10Var2 = ((ok) arrayList.get(arrayList.size() - 1)).window.c;
            int[] iArr = new int[2];
            l10Var2.getLocationOnScreen(iArr);
            Rect rect = new Rect();
            this.o.getWindowVisibleDisplayFrame(rect);
            if (this.p == 1) {
                if (l10Var2.getWidth() + iArr[0] + iD > rect.right) {
                    i = 0;
                } else {
                    i = 1;
                }
            } else if (iArr[0] - iD < 0) {
                i = 1;
            } else {
                i = 0;
            }
            boolean z2 = i == 1;
            this.p = i;
            if (Build.VERSION.SDK_INT >= 26) {
                e01Var.o = childAt;
                i2 = 0;
                i3 = 0;
            } else {
                int[] iArr2 = new int[2];
                this.n.getLocationOnScreen(iArr2);
                int[] iArr3 = new int[2];
                childAt.getLocationOnScreen(iArr3);
                if ((this.m & 7) == 5) {
                    iArr2[0] = this.n.getWidth() + iArr2[0];
                    iArr3[0] = childAt.getWidth() + iArr3[0];
                }
                int i7 = iArr3[0] - iArr2[0];
                i2 = iArr3[1] - iArr2[1];
                i3 = i7;
            }
            if ((this.m & 5) != 5) {
                width = z2 ? i3 + childAt.getWidth() : i3 - iD;
            } else if (z2) {
                width = i3 + iD;
            } else {
                iD = childAt.getWidth();
            }
            e01Var.f = width;
            e01Var.k = true;
            e01Var.j = true;
            e01Var.k(i2);
        } else {
            if (this.q) {
                e01Var.f = this.s;
            }
            if (this.r) {
                e01Var.k(this.t);
            }
            Rect rect2 = this.a;
            e01Var.x = rect2 != null ? new Rect(rect2) : null;
        }
        arrayList.add(new ok(e01Var, menuBuilder, this.p));
        e01Var.b();
        l10 l10Var3 = e01Var.c;
        l10Var3.setOnKeyListener(this);
        if (okVar == null && this.v && menuBuilder.getHeaderTitle() != null) {
            FrameLayout frameLayout = (FrameLayout) layoutInflaterFrom.inflate(ih1.abc_popup_menu_header_item_layout, (ViewGroup) l10Var3, false);
            TextView textView = (TextView) frameLayout.findViewById(R.id.title);
            frameLayout.setEnabled(false);
            textView.setText(menuBuilder.getHeaderTitle());
            l10Var3.addHeaderView(frameLayout, null, false);
            e01Var.b();
        }
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void onCloseMenu(MenuBuilder menuBuilder, boolean z) {
        ArrayList arrayList = this.h;
        int size = arrayList.size();
        int i = 0;
        while (true) {
            if (i >= size) {
                i = -1;
                break;
            } else if (menuBuilder == ((ok) arrayList.get(i)).menu) {
                break;
            } else {
                i++;
            }
        }
        if (i < 0) {
            return;
        }
        int i2 = i + 1;
        if (i2 < arrayList.size()) {
            ((ok) arrayList.get(i2)).menu.close(false);
        }
        ok okVar = (ok) arrayList.remove(i);
        okVar.menu.removeMenuPresenter(this);
        if (this.z) {
            b01.b(okVar.window.z, null);
            okVar.window.z.setAnimationStyle(0);
        }
        okVar.window.dismiss();
        int size2 = arrayList.size();
        if (size2 > 0) {
            this.p = ((ok) arrayList.get(size2 - 1)).position;
        } else {
            this.p = this.n.getLayoutDirection() == 1 ? 0 : 1;
        }
        if (size2 != 0) {
            if (z) {
                ((ok) arrayList.get(0)).menu.close(false);
                return;
            }
            return;
        }
        dismiss();
        MenuPresenter.Callback callback = this.w;
        if (callback != null) {
            callback.onCloseMenu(menuBuilder, true);
        }
        ViewTreeObserver viewTreeObserver = this.x;
        if (viewTreeObserver != null) {
            if (viewTreeObserver.isAlive()) {
                this.x.removeGlobalOnLayoutListener(this.i);
            }
            this.x = null;
        }
        this.o.removeOnAttachStateChangeListener(this.j);
        this.y.onDismiss();
    }

    @Override // android.widget.PopupWindow.OnDismissListener
    public final void onDismiss() {
        ok okVar;
        ArrayList arrayList = this.h;
        int size = arrayList.size();
        int i = 0;
        while (true) {
            if (i >= size) {
                okVar = null;
                break;
            }
            okVar = (ok) arrayList.get(i);
            if (!okVar.window.z.isShowing()) {
                break;
            } else {
                i++;
            }
        }
        if (okVar != null) {
            okVar.menu.close(false);
        }
    }

    @Override // android.view.View.OnKeyListener
    public final boolean onKey(View view, int i, KeyEvent keyEvent) {
        if (keyEvent.getAction() != 1 || i != 82) {
            return false;
        }
        dismiss();
        return true;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final Parcelable onSaveInstanceState() {
        return null;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final boolean onSubMenuSelected(SubMenuBuilder subMenuBuilder) {
        ArrayList arrayList = this.h;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            ok okVar = (ok) obj;
            if (subMenuBuilder == okVar.menu) {
                okVar.window.c.requestFocus();
                return true;
            }
        }
        if (!subMenuBuilder.hasVisibleItems()) {
            return false;
        }
        c(subMenuBuilder);
        MenuPresenter.Callback callback = this.w;
        if (callback != null) {
            callback.onOpenSubMenu(subMenuBuilder);
        }
        return true;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void setCallback(MenuPresenter.Callback callback) {
        this.w = callback;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void updateMenuView(boolean z) {
        ArrayList arrayList = this.h;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            ListAdapter adapter = ((ok) obj).window.c.getAdapter();
            if (adapter instanceof HeaderViewListAdapter) {
                adapter = ((HeaderViewListAdapter) adapter).getWrappedAdapter();
            }
            ((nz0) adapter).notifyDataSetChanged();
        }
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void onRestoreInstanceState(Parcelable parcelable) {
    }
}
