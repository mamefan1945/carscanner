package androidx.appcompat.view.menu;

import android.R;
import android.content.Context;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.view.LayoutInflater;
import android.view.ViewConfiguration;
import android.view.ViewGroup;
import android.widget.AbsListView;
import android.widget.CheckBox;
import android.widget.CompoundButton;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.RadioButton;
import android.widget.TextView;
import defpackage.a32;
import defpackage.f01;
import defpackage.ih1;
import defpackage.ni1;
import defpackage.of1;
import defpackage.rg1;
import defpackage.rh1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ListMenuItemView extends LinearLayout implements f01, AbsListView.SelectionBoundsAdjuster {
    public MenuItemImpl a;
    public ImageView b;
    public RadioButton c;
    public TextView d;
    public CheckBox e;
    public TextView f;
    public ImageView g;
    public ImageView h;
    public LinearLayout i;
    public final Drawable j;
    public final int k;
    public final Context l;
    public boolean m;
    public final Drawable n;
    public final boolean o;
    public LayoutInflater p;
    public boolean q;

    public ListMenuItemView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet);
        a32 a32VarF = a32.f(getContext(), attributeSet, ni1.MenuView, i);
        this.j = a32VarF.b(ni1.MenuView_android_itemBackground);
        int i2 = ni1.MenuView_android_itemTextAppearance;
        TypedArray typedArray = a32VarF.b;
        this.k = typedArray.getResourceId(i2, -1);
        this.m = typedArray.getBoolean(ni1.MenuView_preserveIconSpacing, false);
        this.l = context;
        this.n = a32VarF.b(ni1.MenuView_subMenuArrow);
        TypedArray typedArrayObtainStyledAttributes = context.getTheme().obtainStyledAttributes(null, new int[]{R.attr.divider}, of1.dropDownListViewStyle, 0);
        this.o = typedArrayObtainStyledAttributes.hasValue(0);
        a32VarF.g();
        typedArrayObtainStyledAttributes.recycle();
    }

    private LayoutInflater getInflater() {
        LayoutInflater layoutInflater = this.p;
        if (layoutInflater != null) {
            return layoutInflater;
        }
        LayoutInflater layoutInflaterFrom = LayoutInflater.from(getContext());
        this.p = layoutInflaterFrom;
        return layoutInflaterFrom;
    }

    private void setSubMenuArrowVisible(boolean z) {
        ImageView imageView = this.g;
        if (imageView != null) {
            imageView.setVisibility(z ? 0 : 8);
        }
    }

    @Override // android.widget.AbsListView.SelectionBoundsAdjuster
    public final void adjustListItemSelectionBounds(Rect rect) {
        ImageView imageView = this.h;
        if (imageView == null || imageView.getVisibility() != 0) {
            return;
        }
        LinearLayout.LayoutParams layoutParams = (LinearLayout.LayoutParams) this.h.getLayoutParams();
        rect.top = this.h.getHeight() + layoutParams.topMargin + layoutParams.bottomMargin + rect.top;
    }

    @Override // defpackage.f01
    public MenuItemImpl getItemData() {
        return this.a;
    }

    @Override // defpackage.f01
    public final void initialize(MenuItemImpl menuItemImpl, int i) {
        this.a = menuItemImpl;
        boolean zIsVisible = menuItemImpl.isVisible();
        MenuBuilder menuBuilder = menuItemImpl.n;
        boolean z = false;
        setVisibility(zIsVisible ? 0 : 8);
        setTitle(menuItemImpl.getTitle());
        setCheckable(menuItemImpl.isCheckable());
        if (menuBuilder.isShortcutsVisible()) {
            if ((menuBuilder.isQwertyMode() ? menuItemImpl.j : menuItemImpl.h) != 0) {
                z = true;
            }
        }
        setShortcut(z, menuBuilder.isQwertyMode() ? menuItemImpl.j : menuItemImpl.h);
        setIcon(menuItemImpl.getIcon());
        setEnabled(menuItemImpl.isEnabled());
        setSubMenuArrowVisible(menuItemImpl.hasSubMenu());
        setContentDescription(menuItemImpl.getContentDescription());
    }

    @Override // android.view.View
    public final void onFinishInflate() {
        super.onFinishInflate();
        setBackground(this.j);
        TextView textView = (TextView) findViewById(rg1.title);
        this.d = textView;
        int i = this.k;
        if (i != -1) {
            textView.setTextAppearance(this.l, i);
        }
        this.f = (TextView) findViewById(rg1.shortcut);
        ImageView imageView = (ImageView) findViewById(rg1.submenuarrow);
        this.g = imageView;
        if (imageView != null) {
            imageView.setImageDrawable(this.n);
        }
        this.h = (ImageView) findViewById(rg1.group_divider);
        this.i = (LinearLayout) findViewById(rg1.content);
    }

    @Override // android.widget.LinearLayout, android.view.View
    public final void onMeasure(int i, int i2) {
        if (this.b != null && this.m) {
            ViewGroup.LayoutParams layoutParams = getLayoutParams();
            LinearLayout.LayoutParams layoutParams2 = (LinearLayout.LayoutParams) this.b.getLayoutParams();
            int i3 = layoutParams.height;
            if (i3 > 0 && layoutParams2.width <= 0) {
                layoutParams2.width = i3;
            }
        }
        super.onMeasure(i, i2);
    }

    public void setCheckable(boolean z) {
        CompoundButton compoundButton;
        CompoundButton compoundButton2;
        CompoundButton compoundButton3;
        if (!z && this.c == null && this.e == null) {
            return;
        }
        if (this.a.isExclusiveCheckable()) {
            if (this.c == null) {
                RadioButton radioButton = (RadioButton) getInflater().inflate(ih1.abc_list_menu_item_radio, (ViewGroup) this, false);
                this.c = radioButton;
                LinearLayout linearLayout = this.i;
                if (linearLayout != null) {
                    linearLayout.addView(radioButton, -1);
                } else {
                    addView(radioButton, -1);
                }
            }
            compoundButton = this.c;
            compoundButton2 = this.e;
            compoundButton3 = compoundButton2;
        } else {
            if (this.e == null) {
                CheckBox checkBox = (CheckBox) getInflater().inflate(ih1.abc_list_menu_item_checkbox, (ViewGroup) this, false);
                this.e = checkBox;
                LinearLayout linearLayout2 = this.i;
                if (linearLayout2 != null) {
                    linearLayout2.addView(checkBox, -1);
                } else {
                    addView(checkBox, -1);
                }
            }
            compoundButton = this.e;
            compoundButton2 = this.c;
            compoundButton3 = compoundButton;
        }
        if (!z) {
            if (compoundButton3 != null) {
                compoundButton3.setVisibility(8);
            }
            RadioButton radioButton2 = this.c;
            if (radioButton2 != null) {
                radioButton2.setVisibility(8);
                return;
            }
            return;
        }
        compoundButton.setChecked(this.a.isChecked());
        if (compoundButton.getVisibility() != 0) {
            compoundButton.setVisibility(0);
        }
        if (compoundButton2 == null || compoundButton2.getVisibility() == 8) {
            return;
        }
        compoundButton2.setVisibility(8);
    }

    public void setChecked(boolean z) {
        CompoundButton compoundButton;
        if (this.a.isExclusiveCheckable()) {
            if (this.c == null) {
                RadioButton radioButton = (RadioButton) getInflater().inflate(ih1.abc_list_menu_item_radio, (ViewGroup) this, false);
                this.c = radioButton;
                LinearLayout linearLayout = this.i;
                if (linearLayout != null) {
                    linearLayout.addView(radioButton, -1);
                } else {
                    addView(radioButton, -1);
                }
            }
            compoundButton = this.c;
        } else {
            if (this.e == null) {
                CheckBox checkBox = (CheckBox) getInflater().inflate(ih1.abc_list_menu_item_checkbox, (ViewGroup) this, false);
                this.e = checkBox;
                LinearLayout linearLayout2 = this.i;
                if (linearLayout2 != null) {
                    linearLayout2.addView(checkBox, -1);
                } else {
                    addView(checkBox, -1);
                }
            }
            compoundButton = this.e;
        }
        compoundButton.setChecked(z);
    }

    public void setForceShowIcon(boolean z) {
        this.q = z;
        this.m = z;
    }

    public void setGroupDividerEnabled(boolean z) {
        ImageView imageView = this.h;
        if (imageView != null) {
            imageView.setVisibility((this.o || !z) ? 8 : 0);
        }
    }

    public void setIcon(Drawable drawable) {
        boolean z = this.a.shouldShowIcon() || this.q;
        if (z || this.m) {
            ImageView imageView = this.b;
            if (imageView == null && drawable == null && !this.m) {
                return;
            }
            if (imageView == null) {
                ImageView imageView2 = (ImageView) getInflater().inflate(ih1.abc_list_menu_item_icon, (ViewGroup) this, false);
                this.b = imageView2;
                LinearLayout linearLayout = this.i;
                if (linearLayout != null) {
                    linearLayout.addView(imageView2, 0);
                } else {
                    addView(imageView2, 0);
                }
            }
            if (drawable == null && !this.m) {
                this.b.setVisibility(8);
                return;
            }
            ImageView imageView3 = this.b;
            if (!z) {
                drawable = null;
            }
            imageView3.setImageDrawable(drawable);
            if (this.b.getVisibility() != 0) {
                this.b.setVisibility(0);
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:12:0x001d  */
    public void setShortcut(boolean z, char c) {
        int i;
        String string;
        if (z) {
            MenuItemImpl menuItemImpl = this.a;
            MenuBuilder menuBuilder = menuItemImpl.n;
            if (menuBuilder.isShortcutsVisible()) {
                if ((menuBuilder.isQwertyMode() ? menuItemImpl.j : menuItemImpl.h) != 0) {
                    i = 0;
                } else {
                    i = 8;
                }
            } else {
                i = 8;
            }
        } else {
            i = 8;
        }
        if (i == 0) {
            TextView textView = this.f;
            MenuItemImpl menuItemImpl2 = this.a;
            MenuBuilder menuBuilder2 = menuItemImpl2.n;
            char c2 = menuBuilder2.isQwertyMode() ? menuItemImpl2.j : menuItemImpl2.h;
            if (c2 == 0) {
                string = "";
            } else {
                Resources resources = menuBuilder2.getContext().getResources();
                StringBuilder sb = new StringBuilder();
                if (ViewConfiguration.get(menuBuilder2.getContext()).hasPermanentMenuKey()) {
                    sb.append(resources.getString(rh1.abc_prepend_shortcut_label));
                }
                int i2 = menuBuilder2.isQwertyMode() ? menuItemImpl2.k : menuItemImpl2.i;
                MenuItemImpl.a(i2, 65536, resources.getString(rh1.abc_menu_meta_shortcut_label), sb);
                MenuItemImpl.a(i2, 4096, resources.getString(rh1.abc_menu_ctrl_shortcut_label), sb);
                MenuItemImpl.a(i2, 2, resources.getString(rh1.abc_menu_alt_shortcut_label), sb);
                MenuItemImpl.a(i2, 1, resources.getString(rh1.abc_menu_shift_shortcut_label), sb);
                MenuItemImpl.a(i2, 4, resources.getString(rh1.abc_menu_sym_shortcut_label), sb);
                MenuItemImpl.a(i2, 8, resources.getString(rh1.abc_menu_function_shortcut_label), sb);
                if (c2 == '\b') {
                    sb.append(resources.getString(rh1.abc_menu_delete_shortcut_label));
                } else if (c2 == '\n') {
                    sb.append(resources.getString(rh1.abc_menu_enter_shortcut_label));
                } else if (c2 != ' ') {
                    sb.append(c2);
                } else {
                    sb.append(resources.getString(rh1.abc_menu_space_shortcut_label));
                }
                string = sb.toString();
            }
            textView.setText(string);
        }
        if (this.f.getVisibility() != i) {
            this.f.setVisibility(i);
        }
    }

    public void setTitle(CharSequence charSequence) {
        TextView textView = this.d;
        if (charSequence == null) {
            if (textView.getVisibility() != 8) {
                this.d.setVisibility(8);
            }
        } else {
            textView.setText(charSequence);
            if (this.d.getVisibility() != 0) {
                this.d.setVisibility(0);
            }
        }
    }

    public ListMenuItemView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, of1.listMenuViewStyle);
    }
}
