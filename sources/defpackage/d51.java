package defpackage;

import android.content.res.ColorStateList;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.RippleDrawable;
import android.view.LayoutInflater;
import android.view.SubMenu;
import android.view.ViewGroup;
import android.widget.FrameLayout;
import android.widget.TextView;
import androidx.appcompat.view.menu.MenuItemImpl;
import androidx.core.view.ViewCompat;
import androidx.core.widget.TextViewCompat;
import androidx.recyclerview.widget.RecyclerView;
import com.google.android.material.internal.NavigationMenuItemView;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d51 extends RecyclerView.Adapter {
    public final ArrayList a = new ArrayList();
    public MenuItemImpl b;
    public boolean c;
    public final /* synthetic */ l51 d;

    public d51(l51 l51Var) {
        this.d = l51Var;
        a();
    }

    public final void a() {
        boolean z;
        if (this.c) {
            return;
        }
        this.c = true;
        ArrayList arrayList = this.a;
        arrayList.clear();
        arrayList.add(new e51());
        l51 l51Var = this.d;
        int size = l51Var.d.getVisibleItems().size();
        boolean z2 = false;
        int i = -1;
        int i2 = 0;
        boolean z3 = false;
        int size2 = 0;
        while (i2 < size) {
            MenuItemImpl menuItemImpl = l51Var.d.getVisibleItems().get(i2);
            if (menuItemImpl.isChecked()) {
                b(menuItemImpl);
            }
            if (menuItemImpl.isCheckable()) {
                menuItemImpl.setExclusiveCheckable(z2);
            }
            if (menuItemImpl.hasSubMenu()) {
                SubMenu subMenu = menuItemImpl.getSubMenu();
                if (subMenu.hasVisibleItems()) {
                    if (i2 != 0) {
                        arrayList.add(new g51(l51Var.B, z2 ? 1 : 0));
                    }
                    arrayList.add(new h51(menuItemImpl));
                    int size3 = subMenu.size();
                    int i3 = z2 ? 1 : 0;
                    int i4 = i3;
                    while (i3 < size3) {
                        MenuItemImpl menuItemImpl2 = (MenuItemImpl) subMenu.getItem(i3);
                        if (menuItemImpl2.isVisible()) {
                            if (i4 == 0 && menuItemImpl2.getIcon() != null) {
                                i4 = 1;
                            }
                            if (menuItemImpl2.isCheckable()) {
                                menuItemImpl2.setExclusiveCheckable(z2);
                            }
                            if (menuItemImpl.isChecked()) {
                                b(menuItemImpl);
                            }
                            arrayList.add(new h51(menuItemImpl2));
                        }
                        i3++;
                        z2 = false;
                    }
                    if (i4 != 0) {
                        int size4 = arrayList.size();
                        for (int size5 = arrayList.size(); size5 < size4; size5++) {
                            ((h51) arrayList.get(size5)).b = true;
                        }
                    }
                }
                z = true;
            } else {
                int groupId = menuItemImpl.getGroupId();
                if (groupId != i) {
                    size2 = arrayList.size();
                    z3 = menuItemImpl.getIcon() != null;
                    if (i2 != 0) {
                        size2++;
                        int i5 = l51Var.B;
                        arrayList.add(new g51(i5, i5));
                    }
                } else {
                    if (!z3 && menuItemImpl.getIcon() != null) {
                        int size6 = arrayList.size();
                        for (int i6 = size2; i6 < size6; i6++) {
                            ((h51) arrayList.get(i6)).b = true;
                        }
                        z = true;
                        z3 = true;
                    }
                    h51 h51Var = new h51(menuItemImpl);
                    h51Var.b = z3;
                    arrayList.add(h51Var);
                    i = groupId;
                }
                z = true;
                h51 h51Var2 = new h51(menuItemImpl);
                h51Var2.b = z3;
                arrayList.add(h51Var2);
                i = groupId;
            }
            i2++;
            z2 = false;
        }
        this.c = z2 ? 1 : 0;
    }

    public final void b(MenuItemImpl menuItemImpl) {
        if (this.b == menuItemImpl || !menuItemImpl.isCheckable()) {
            return;
        }
        MenuItemImpl menuItemImpl2 = this.b;
        if (menuItemImpl2 != null) {
            menuItemImpl2.setChecked(false);
        }
        this.b = menuItemImpl;
        menuItemImpl.setChecked(true);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final int getItemCount() {
        return this.a.size();
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final long getItemId(int i) {
        return i;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final int getItemViewType(int i) {
        f51 f51Var = (f51) this.a.get(i);
        if (f51Var instanceof g51) {
            return 2;
        }
        if (f51Var instanceof e51) {
            return 3;
        }
        if (f51Var instanceof h51) {
            return ((h51) f51Var).a.hasSubMenu() ? 1 : 0;
        }
        t31.b("Unknown item type.");
        return 0;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final void onBindViewHolder(RecyclerView.ViewHolder viewHolder, int i) {
        k51 k51Var = (k51) viewHolder;
        int itemViewType = getItemViewType(i);
        ArrayList arrayList = this.a;
        l51 l51Var = this.d;
        if (itemViewType != 0) {
            if (itemViewType != 1) {
                if (itemViewType != 2) {
                    return;
                }
                g51 g51Var = (g51) arrayList.get(i);
                k51Var.itemView.setPadding(l51Var.t, g51Var.a, l51Var.u, g51Var.b);
                return;
            }
            TextView textView = (TextView) k51Var.itemView;
            textView.setText(((h51) arrayList.get(i)).a.getTitle());
            TextViewCompat.setTextAppearance(textView, l51Var.h);
            textView.setPadding(l51Var.v, textView.getPaddingTop(), l51Var.w, textView.getPaddingBottom());
            ColorStateList colorStateList = l51Var.i;
            if (colorStateList != null) {
                textView.setTextColor(colorStateList);
            }
            ViewCompat.setAccessibilityDelegate(textView, new c51(this, i, true));
            return;
        }
        NavigationMenuItemView navigationMenuItemView = (NavigationMenuItemView) k51Var.itemView;
        navigationMenuItemView.setIconTintList(l51Var.m);
        navigationMenuItemView.setTextAppearance(l51Var.j);
        ColorStateList colorStateList2 = l51Var.l;
        if (colorStateList2 != null) {
            navigationMenuItemView.setTextColor(colorStateList2);
        }
        Drawable drawable = l51Var.n;
        ViewCompat.setBackground(navigationMenuItemView, drawable != null ? drawable.getConstantState().newDrawable() : null);
        RippleDrawable rippleDrawable = l51Var.o;
        if (rippleDrawable != null) {
            navigationMenuItemView.setForeground(rippleDrawable.getConstantState().newDrawable());
        }
        h51 h51Var = (h51) arrayList.get(i);
        navigationMenuItemView.setNeedsEmptyIcon(h51Var.b);
        int i2 = l51Var.p;
        int i3 = l51Var.q;
        navigationMenuItemView.setPadding(i2, i3, i2, i3);
        navigationMenuItemView.setIconPadding(l51Var.r);
        if (l51Var.x) {
            navigationMenuItemView.setIconSize(l51Var.s);
        }
        navigationMenuItemView.setMaxLines(l51Var.z);
        MenuItemImpl menuItemImpl = h51Var.a;
        navigationMenuItemView.i = l51Var.k;
        navigationMenuItemView.initialize(menuItemImpl, 0);
        ViewCompat.setAccessibilityDelegate(navigationMenuItemView, new c51(this, i, false));
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final RecyclerView.ViewHolder onCreateViewHolder(ViewGroup viewGroup, int i) {
        l51 l51Var = this.d;
        if (i == 0) {
            LayoutInflater layoutInflater = l51Var.g;
            i1 i1Var = l51Var.D;
            j51 j51Var = new j51(layoutInflater.inflate(hh1.design_navigation_item, viewGroup, false));
            j51Var.itemView.setOnClickListener(i1Var);
            return j51Var;
        }
        if (i == 1) {
            return new b51(l51Var.g.inflate(hh1.design_navigation_item_subheader, viewGroup, false));
        }
        if (i == 2) {
            return new b51(l51Var.g.inflate(hh1.design_navigation_item_separator, viewGroup, false));
        }
        if (i != 3) {
            return null;
        }
        return new b51(l51Var.b);
    }

    @Override // androidx.recyclerview.widget.RecyclerView.Adapter
    public final void onViewRecycled(RecyclerView.ViewHolder viewHolder) {
        k51 k51Var = (k51) viewHolder;
        if (k51Var instanceof j51) {
            NavigationMenuItemView navigationMenuItemView = (NavigationMenuItemView) k51Var.itemView;
            FrameLayout frameLayout = navigationMenuItemView.k;
            if (frameLayout != null) {
                frameLayout.removeAllViews();
            }
            navigationMenuItemView.j.setCompoundDrawables(null, null, null, null);
        }
    }
}
