package androidx.appcompat.view.menu;

import android.R;
import android.content.Context;
import android.content.res.Resources;
import android.graphics.Rect;
import android.os.Parcelable;
import android.view.Gravity;
import android.view.KeyEvent;
import android.view.LayoutInflater;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewTreeObserver;
import android.widget.FrameLayout;
import android.widget.ListView;
import android.widget.PopupWindow;
import android.widget.TextView;
import defpackage.bg1;
import defpackage.e01;
import defpackage.f9;
import defpackage.ih1;
import defpackage.l10;
import defpackage.m9;
import defpackage.mk;
import defpackage.my1;
import defpackage.nz0;
import defpackage.zz0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f extends zz0 implements PopupWindow.OnDismissListener, View.OnKeyListener {
    public static final int u = ih1.abc_popup_menu_item_layout;
    public final Context b;
    public final MenuBuilder c;
    public final nz0 d;
    public final boolean e;
    public final int f;
    public final int g;
    public final e01 h;
    public PopupWindow.OnDismissListener k;
    public View l;
    public View m;
    public MenuPresenter.Callback n;
    public ViewTreeObserver o;
    public boolean p;
    public boolean q;
    public int r;
    public boolean t;
    public final m9 i = new m9(this, 4);
    public final mk j = new mk(this, 5);
    public int s = 0;

    public f(Context context, MenuBuilder menuBuilder, View view, int i, boolean z) {
        this.b = context;
        this.c = menuBuilder;
        this.e = z;
        this.d = new nz0(menuBuilder, LayoutInflater.from(context), z, u);
        this.g = i;
        Resources resources = context.getResources();
        this.f = Math.max(resources.getDisplayMetrics().widthPixels / 2, resources.getDimensionPixelSize(bg1.abc_config_prefDialogWidth));
        this.l = view;
        this.h = new e01(context, null, i, 0);
        menuBuilder.addMenuPresenter(this, context);
    }

    @Override // defpackage.pu1
    public final boolean a() {
        return !this.p && this.h.z.isShowing();
    }

    @Override // defpackage.pu1
    public final void b() {
        View view;
        if (a()) {
            return;
        }
        if (this.p || (view = this.l) == null) {
            my1.k("StandardMenuPopup cannot be used without an anchor");
            return;
        }
        this.m = view;
        e01 e01Var = this.h;
        f9 f9Var = e01Var.z;
        f9 f9Var2 = e01Var.z;
        f9Var.setOnDismissListener(this);
        e01Var.p = this;
        e01Var.y = true;
        f9Var2.setFocusable(true);
        View view2 = this.m;
        boolean z = this.o == null;
        ViewTreeObserver viewTreeObserver = view2.getViewTreeObserver();
        this.o = viewTreeObserver;
        if (z) {
            viewTreeObserver.addOnGlobalLayoutListener(this.i);
        }
        view2.addOnAttachStateChangeListener(this.j);
        e01Var.o = view2;
        e01Var.l = this.s;
        boolean z2 = this.q;
        Context context = this.b;
        nz0 nz0Var = this.d;
        if (!z2) {
            this.r = zz0.d(nz0Var, context, this.f);
            this.q = true;
        }
        e01Var.q(this.r);
        f9Var2.setInputMethodMode(2);
        Rect rect = this.a;
        e01Var.x = rect != null ? new Rect(rect) : null;
        e01Var.b();
        l10 l10Var = e01Var.c;
        l10Var.setOnKeyListener(this);
        if (this.t) {
            MenuBuilder menuBuilder = this.c;
            if (menuBuilder.getHeaderTitle() != null) {
                FrameLayout frameLayout = (FrameLayout) LayoutInflater.from(context).inflate(ih1.abc_popup_menu_header_item_layout, (ViewGroup) l10Var, false);
                TextView textView = (TextView) frameLayout.findViewById(R.id.title);
                if (textView != null) {
                    textView.setText(menuBuilder.getHeaderTitle());
                }
                frameLayout.setEnabled(false);
                l10Var.addHeaderView(frameLayout, null, false);
            }
        }
        e01Var.o(nz0Var);
        e01Var.b();
    }

    @Override // defpackage.pu1
    public final void dismiss() {
        if (a()) {
            this.h.dismiss();
        }
    }

    @Override // defpackage.zz0
    public final void e(View view) {
        this.l = view;
    }

    @Override // defpackage.zz0
    public final void f(boolean z) {
        this.d.c = z;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final boolean flagActionItems() {
        return false;
    }

    @Override // defpackage.zz0
    public final void g(int i) {
        this.s = i;
    }

    @Override // defpackage.pu1
    public final ListView h() {
        return this.h.c;
    }

    @Override // defpackage.zz0
    public final void i(int i) {
        this.h.f = i;
    }

    @Override // defpackage.zz0
    public final void j(PopupWindow.OnDismissListener onDismissListener) {
        this.k = onDismissListener;
    }

    @Override // defpackage.zz0
    public final void k(boolean z) {
        this.t = z;
    }

    @Override // defpackage.zz0
    public final void l(int i) {
        this.h.k(i);
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void onCloseMenu(MenuBuilder menuBuilder, boolean z) {
        if (menuBuilder != this.c) {
            return;
        }
        dismiss();
        MenuPresenter.Callback callback = this.n;
        if (callback != null) {
            callback.onCloseMenu(menuBuilder, z);
        }
    }

    @Override // android.widget.PopupWindow.OnDismissListener
    public final void onDismiss() {
        this.p = true;
        this.c.close();
        ViewTreeObserver viewTreeObserver = this.o;
        if (viewTreeObserver != null) {
            if (!viewTreeObserver.isAlive()) {
                this.o = this.m.getViewTreeObserver();
            }
            this.o.removeGlobalOnLayoutListener(this.i);
            this.o = null;
        }
        this.m.removeOnAttachStateChangeListener(this.j);
        PopupWindow.OnDismissListener onDismissListener = this.k;
        if (onDismissListener != null) {
            onDismissListener.onDismiss();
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
        boolean z;
        if (subMenuBuilder.hasVisibleItems()) {
            e eVar = new e(this.b, subMenuBuilder, this.m, this.e, this.g, 0);
            MenuPresenter.Callback callback = this.n;
            eVar.h = callback;
            zz0 zz0Var = eVar.i;
            if (zz0Var != null) {
                zz0Var.setCallback(callback);
            }
            int size = subMenuBuilder.size();
            int i = 0;
            while (true) {
                if (i >= size) {
                    z = false;
                    break;
                }
                MenuItem item = subMenuBuilder.getItem(i);
                if (item.isVisible() && item.getIcon() != null) {
                    z = true;
                    break;
                }
                i++;
            }
            eVar.g = z;
            zz0 zz0Var2 = eVar.i;
            if (zz0Var2 != null) {
                zz0Var2.f(z);
            }
            eVar.j = this.k;
            this.k = null;
            this.c.close(false);
            e01 e01Var = this.h;
            int width = e01Var.f;
            int iN = e01Var.n();
            if ((Gravity.getAbsoluteGravity(this.s, this.l.getLayoutDirection()) & 7) == 5) {
                width += this.l.getWidth();
            }
            if (!eVar.b()) {
                if (eVar.e != null) {
                    eVar.d(width, iN, true, true);
                }
            }
            MenuPresenter.Callback callback2 = this.n;
            if (callback2 != null) {
                callback2.onOpenSubMenu(subMenuBuilder);
            }
            return true;
        }
        return false;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void setCallback(MenuPresenter.Callback callback) {
        this.n = callback;
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void updateMenuView(boolean z) {
        this.q = false;
        nz0 nz0Var = this.d;
        if (nz0Var != null) {
            nz0Var.notifyDataSetChanged();
        }
    }

    @Override // androidx.appcompat.view.menu.MenuPresenter
    public final void onRestoreInstanceState(Parcelable parcelable) {
    }
}
