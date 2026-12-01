package androidx.appcompat.app;

import android.R;
import android.content.Context;
import android.content.DialogInterface;
import android.database.Cursor;
import android.graphics.drawable.Drawable;
import android.os.Bundle;
import android.os.Message;
import android.text.TextUtils;
import android.util.TypedValue;
import android.view.ContextThemeWrapper;
import android.view.KeyEvent;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.widget.AdapterView;
import android.widget.Button;
import android.widget.FrameLayout;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.ListAdapter;
import android.widget.ListView;
import android.widget.SimpleCursorAdapter;
import android.widget.TextView;
import androidx.appcompat.widget.LinearLayoutCompat;
import androidx.core.view.ViewCompat;
import androidx.core.widget.NestedScrollView;
import defpackage.b6;
import defpackage.d6;
import defpackage.e6;
import defpackage.i1;
import defpackage.of1;
import defpackage.p11;
import defpackage.qf;
import defpackage.rg1;
import defpackage.w5;
import defpackage.x5;
import defpackage.y5;
import defpackage.z5;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AlertDialog extends AppCompatDialog implements DialogInterface {
    public final e6 d;

    public AlertDialog(Context context, int i) {
        super(context, c(context, i));
        this.d = new e6(getContext(), this, getWindow());
    }

    public static int c(Context context, int i) {
        if (((i >>> 24) & p11.ACTION_MASK) >= 1) {
            return i;
        }
        TypedValue typedValue = new TypedValue();
        context.getTheme().resolveAttribute(of1.alertDialogTheme, typedValue, true);
        return typedValue.resourceId;
    }

    public Button getButton(int i) {
        e6 e6Var = this.d;
        if (i == -3) {
            return e6Var.w;
        }
        if (i == -2) {
            return e6Var.s;
        }
        if (i == -1) {
            return e6Var.o;
        }
        e6Var.getClass();
        return null;
    }

    public ListView getListView() {
        return this.d.g;
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$UnknownArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    @Override // androidx.appcompat.app.AppCompatDialog, androidx.activity.ComponentDialog, android.app.Dialog
    public final void onCreate(Bundle bundle) {
        int i;
        View view;
        int i2;
        ListAdapter listAdapter;
        View viewFindViewById;
        super.onCreate(bundle);
        e6 e6Var = this.d;
        e6Var.b.setContentView(e6Var.J);
        Context context = e6Var.a;
        Window window = e6Var.c;
        View viewFindViewById2 = window.findViewById(rg1.parentPanel);
        int i3 = rg1.topPanel;
        View viewFindViewById3 = viewFindViewById2.findViewById(i3);
        int i4 = rg1.contentPanel;
        View viewFindViewById4 = viewFindViewById2.findViewById(i4);
        int i5 = rg1.buttonPanel;
        View viewFindViewById5 = viewFindViewById2.findViewById(i5);
        ViewGroup viewGroup = (ViewGroup) viewFindViewById2.findViewById(rg1.customPanel);
        View viewInflate = e6Var.h;
        if (viewInflate == null) {
            viewInflate = e6Var.i != 0 ? LayoutInflater.from(context).inflate(e6Var.i, viewGroup, false) : null;
        }
        boolean z = viewInflate != null;
        if (!z || !e6.a(viewInflate)) {
            window.setFlags(131072, 131072);
        }
        if (z) {
            FrameLayout frameLayout = (FrameLayout) window.findViewById(rg1.custom);
            frameLayout.addView(viewInflate, new ViewGroup.LayoutParams(-1, -1));
            if (e6Var.n) {
                frameLayout.setPadding(e6Var.j, e6Var.k, e6Var.l, e6Var.m);
            }
            if (e6Var.g != null) {
                ((LinearLayout.LayoutParams) ((LinearLayoutCompat.LayoutParams) viewGroup.getLayoutParams())).weight = qf.HUE_RED;
            }
        } else {
            viewGroup.setVisibility(8);
        }
        View viewFindViewById6 = viewGroup.findViewById(i3);
        View viewFindViewById7 = viewGroup.findViewById(i4);
        View viewFindViewById8 = viewGroup.findViewById(i5);
        ViewGroup viewGroupB = e6.b(viewFindViewById6, viewFindViewById3);
        ViewGroup viewGroupB2 = e6.b(viewFindViewById7, viewFindViewById4);
        ViewGroup viewGroupB3 = e6.b(viewFindViewById8, viewFindViewById5);
        NestedScrollView nestedScrollView = (NestedScrollView) window.findViewById(rg1.scrollView);
        e6Var.A = nestedScrollView;
        nestedScrollView.setFocusable(false);
        e6Var.A.setNestedScrollingEnabled(false);
        TextView textView = (TextView) viewGroupB2.findViewById(R.id.message);
        e6Var.F = textView;
        if (textView != null) {
            CharSequence charSequence = e6Var.f;
            if (charSequence != null) {
                textView.setText(charSequence);
            } else {
                textView.setVisibility(8);
                e6Var.A.removeView(e6Var.F);
                if (e6Var.g != null) {
                    ViewGroup viewGroup2 = (ViewGroup) e6Var.A.getParent();
                    int iIndexOfChild = viewGroup2.indexOfChild(e6Var.A);
                    viewGroup2.removeViewAt(iIndexOfChild);
                    viewGroup2.addView(e6Var.g, iIndexOfChild, new ViewGroup.LayoutParams(-1, -1));
                } else {
                    viewGroupB2.setVisibility(8);
                }
            }
        }
        int i6 = e6Var.d;
        Button button = (Button) viewGroupB3.findViewById(R.id.button1);
        e6Var.o = button;
        i1 i1Var = e6Var.Q;
        button.setOnClickListener(i1Var);
        if (TextUtils.isEmpty(e6Var.p) && e6Var.r == null) {
            e6Var.o.setVisibility(8);
            i = 0;
        } else {
            e6Var.o.setText(e6Var.p);
            Drawable drawable = e6Var.r;
            if (drawable != null) {
                drawable.setBounds(0, 0, i6, i6);
                e6Var.o.setCompoundDrawables(e6Var.r, null, null, null);
            }
            e6Var.o.setVisibility(0);
            i = 1;
        }
        Button button2 = (Button) viewGroupB3.findViewById(R.id.button2);
        e6Var.s = button2;
        button2.setOnClickListener(i1Var);
        if (TextUtils.isEmpty(e6Var.t) && e6Var.v == null) {
            e6Var.s.setVisibility(8);
        } else {
            e6Var.s.setText(e6Var.t);
            Drawable drawable2 = e6Var.v;
            if (drawable2 != null) {
                drawable2.setBounds(0, 0, i6, i6);
                e6Var.s.setCompoundDrawables(e6Var.v, null, null, null);
            }
            e6Var.s.setVisibility(0);
            i |= 2;
        }
        Button button3 = (Button) viewGroupB3.findViewById(R.id.button3);
        e6Var.w = button3;
        button3.setOnClickListener(i1Var);
        if (TextUtils.isEmpty(e6Var.x) && e6Var.z == null) {
            e6Var.w.setVisibility(8);
            view = null;
        } else {
            e6Var.w.setText(e6Var.x);
            Drawable drawable3 = e6Var.z;
            if (drawable3 != null) {
                drawable3.setBounds(0, 0, i6, i6);
                view = null;
                e6Var.w.setCompoundDrawables(e6Var.z, null, null, null);
            } else {
                view = null;
            }
            e6Var.w.setVisibility(0);
            i |= 4;
        }
        TypedValue typedValue = new TypedValue();
        context.getTheme().resolveAttribute(of1.alertDialogCenterButtons, typedValue, true);
        if (typedValue.data != 0) {
            if (i == 1) {
                Button button4 = e6Var.o;
                LinearLayout.LayoutParams layoutParams = (LinearLayout.LayoutParams) button4.getLayoutParams();
                layoutParams.gravity = 1;
                layoutParams.weight = 0.5f;
                button4.setLayoutParams(layoutParams);
            } else if (i == 2) {
                Button button5 = e6Var.s;
                LinearLayout.LayoutParams layoutParams2 = (LinearLayout.LayoutParams) button5.getLayoutParams();
                layoutParams2.gravity = 1;
                layoutParams2.weight = 0.5f;
                button5.setLayoutParams(layoutParams2);
            } else if (i == 4) {
                Button button6 = e6Var.w;
                LinearLayout.LayoutParams layoutParams3 = (LinearLayout.LayoutParams) button6.getLayoutParams();
                layoutParams3.gravity = 1;
                layoutParams3.weight = 0.5f;
                button6.setLayoutParams(layoutParams3);
            }
        }
        if (i == 0) {
            viewGroupB3.setVisibility(8);
        }
        if (e6Var.G != null) {
            viewGroupB.addView(e6Var.G, 0, new ViewGroup.LayoutParams(-1, -2));
            window.findViewById(rg1.title_template).setVisibility(8);
        } else {
            e6Var.D = (ImageView) window.findViewById(R.id.icon);
            if (TextUtils.isEmpty(e6Var.e) || !e6Var.O) {
                window.findViewById(rg1.title_template).setVisibility(8);
                e6Var.D.setVisibility(8);
                viewGroupB.setVisibility(8);
            } else {
                TextView textView2 = (TextView) window.findViewById(rg1.alertTitle);
                e6Var.E = textView2;
                textView2.setText(e6Var.e);
                int i7 = e6Var.B;
                if (i7 != 0) {
                    e6Var.D.setImageResource(i7);
                } else {
                    Drawable drawable4 = e6Var.C;
                    if (drawable4 != null) {
                        e6Var.D.setImageDrawable(drawable4);
                    } else {
                        e6Var.E.setPadding(e6Var.D.getPaddingLeft(), e6Var.D.getPaddingTop(), e6Var.D.getPaddingRight(), e6Var.D.getPaddingBottom());
                        e6Var.D.setVisibility(8);
                    }
                }
            }
        }
        boolean z2 = viewGroup.getVisibility() != 8;
        boolean z3 = (viewGroupB == null || viewGroupB.getVisibility() == 8) ? 0 : 1;
        boolean z4 = viewGroupB3.getVisibility() != 8;
        if (!z4 && (viewFindViewById = viewGroupB2.findViewById(rg1.textSpacerNoButtons)) != null) {
            viewFindViewById.setVisibility(0);
        }
        if (z3 != 0) {
            NestedScrollView nestedScrollView2 = e6Var.A;
            if (nestedScrollView2 != null) {
                nestedScrollView2.setClipToPadding(true);
            }
            View viewFindViewById9 = (e6Var.f == null && e6Var.g == null) ? view : viewGroupB.findViewById(rg1.titleDividerNoCustom);
            i2 = 0;
            if (viewFindViewById9 != null) {
                viewFindViewById9.setVisibility(0);
            }
        } else {
            i2 = 0;
            View viewFindViewById10 = viewGroupB2.findViewById(rg1.textSpacerNoTitle);
            if (viewFindViewById10 != null) {
                viewFindViewById10.setVisibility(0);
            }
        }
        AlertController$RecycleListView alertController$RecycleListView = e6Var.g;
        if (alertController$RecycleListView != null) {
            alertController$RecycleListView.setHasDecor(z3, z4);
        }
        if (!z2) {
            View view2 = e6Var.g;
            if (view2 == null) {
                view2 = e6Var.A;
            }
            if (view2 != null) {
                int i8 = z4 ? 2 : i2;
                View viewFindViewById11 = window.findViewById(rg1.scrollIndicatorUp);
                View viewFindViewById12 = window.findViewById(rg1.scrollIndicatorDown);
                ViewCompat.setScrollIndicators(view2, z3 | i8, 3);
                if (viewFindViewById11 != null) {
                    viewGroupB2.removeView(viewFindViewById11);
                }
                if (viewFindViewById12 != null) {
                    viewGroupB2.removeView(viewFindViewById12);
                }
            }
        }
        AlertController$RecycleListView alertController$RecycleListView2 = e6Var.g;
        if (alertController$RecycleListView2 == null || (listAdapter = e6Var.H) == null) {
            return;
        }
        alertController$RecycleListView2.setAdapter(listAdapter);
        int i9 = e6Var.I;
        if (i9 > -1) {
            alertController$RecycleListView2.setItemChecked(i9, true);
            alertController$RecycleListView2.setSelection(i9);
        }
    }

    @Override // android.app.Dialog, android.view.KeyEvent.Callback
    public final boolean onKeyDown(int i, KeyEvent keyEvent) {
        NestedScrollView nestedScrollView = this.d.A;
        if (nestedScrollView == null || !nestedScrollView.executeKeyEvent(keyEvent)) {
            return super.onKeyDown(i, keyEvent);
        }
        return true;
    }

    @Override // android.app.Dialog, android.view.KeyEvent.Callback
    public final boolean onKeyUp(int i, KeyEvent keyEvent) {
        NestedScrollView nestedScrollView = this.d.A;
        if (nestedScrollView == null || !nestedScrollView.executeKeyEvent(keyEvent)) {
            return super.onKeyUp(i, keyEvent);
        }
        return true;
    }

    public void setButton(int i, CharSequence charSequence, Message message) {
        this.d.c(i, charSequence, null, message, null);
    }

    public void setCustomTitle(View view) {
        this.d.G = view;
    }

    public void setIcon(Drawable drawable) {
        e6 e6Var = this.d;
        e6Var.C = drawable;
        e6Var.B = 0;
        ImageView imageView = e6Var.D;
        if (imageView != null) {
            if (drawable == null) {
                imageView.setVisibility(8);
            } else {
                imageView.setVisibility(0);
                e6Var.D.setImageDrawable(drawable);
            }
        }
    }

    public void setIconAttribute(int i) {
        TypedValue typedValue = new TypedValue();
        getContext().getTheme().resolveAttribute(i, typedValue, true);
        this.d.d(typedValue.resourceId);
    }

    public void setMessage(CharSequence charSequence) {
        e6 e6Var = this.d;
        e6Var.f = charSequence;
        TextView textView = e6Var.F;
        if (textView != null) {
            textView.setText(charSequence);
        }
    }

    @Override // androidx.appcompat.app.AppCompatDialog, android.app.Dialog
    public final void setTitle(CharSequence charSequence) {
        super.setTitle(charSequence);
        e6 e6Var = this.d;
        e6Var.e = charSequence;
        TextView textView = e6Var.E;
        if (textView != null) {
            textView.setText(charSequence);
        }
    }

    public void setView(View view, int i, int i2, int i3, int i4) {
        e6 e6Var = this.d;
        e6Var.h = view;
        e6Var.i = 0;
        e6Var.n = true;
        e6Var.j = i;
        e6Var.k = i2;
        e6Var.l = i3;
        e6Var.m = i4;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public final b6 a;
        public final int b;

        public Builder(Context context, int i) {
            this.a = new b6(new ContextThemeWrapper(context, AlertDialog.c(context, i)));
            this.b = i;
        }

        public AlertDialog create() {
            AlertController$RecycleListView alertController$RecycleListView;
            ListAdapter simpleCursorAdapter;
            b6 b6Var = this.a;
            AlertDialog alertDialog = new AlertDialog(b6Var.mContext, this.b);
            View view = b6Var.mCustomTitleView;
            e6 e6Var = alertDialog.d;
            if (view != null) {
                e6Var.G = view;
            } else {
                CharSequence charSequence = b6Var.mTitle;
                if (charSequence != null) {
                    e6Var.e = charSequence;
                    TextView textView = e6Var.E;
                    if (textView != null) {
                        textView.setText(charSequence);
                    }
                }
                Drawable drawable = b6Var.mIcon;
                if (drawable != null) {
                    e6Var.C = drawable;
                    e6Var.B = 0;
                    ImageView imageView = e6Var.D;
                    if (imageView != null) {
                        imageView.setVisibility(0);
                        e6Var.D.setImageDrawable(drawable);
                    }
                }
                int i = b6Var.mIconId;
                if (i != 0) {
                    e6Var.d(i);
                }
                int i2 = b6Var.mIconAttrId;
                if (i2 != 0) {
                    e6Var.getClass();
                    TypedValue typedValue = new TypedValue();
                    e6Var.a.getTheme().resolveAttribute(i2, typedValue, true);
                    e6Var.d(typedValue.resourceId);
                }
            }
            CharSequence charSequence2 = b6Var.mMessage;
            if (charSequence2 != null) {
                e6Var.f = charSequence2;
                TextView textView2 = e6Var.F;
                if (textView2 != null) {
                    textView2.setText(charSequence2);
                }
            }
            CharSequence charSequence3 = b6Var.mPositiveButtonText;
            if (charSequence3 != null || b6Var.mPositiveButtonIcon != null) {
                e6Var.c(-1, charSequence3, b6Var.mPositiveButtonListener, null, b6Var.mPositiveButtonIcon);
            }
            CharSequence charSequence4 = b6Var.mNegativeButtonText;
            if (charSequence4 != null || b6Var.mNegativeButtonIcon != null) {
                e6Var.c(-2, charSequence4, b6Var.mNegativeButtonListener, null, b6Var.mNegativeButtonIcon);
            }
            CharSequence charSequence5 = b6Var.mNeutralButtonText;
            if (charSequence5 != null || b6Var.mNeutralButtonIcon != null) {
                e6Var.c(-3, charSequence5, b6Var.mNeutralButtonListener, null, b6Var.mNeutralButtonIcon);
            }
            if (b6Var.mItems != null || b6Var.mCursor != null || b6Var.mAdapter != null) {
                AlertController$RecycleListView alertController$RecycleListView2 = (AlertController$RecycleListView) b6Var.mInflater.inflate(e6Var.K, (ViewGroup) null);
                if (!b6Var.mIsMultiChoice) {
                    alertController$RecycleListView = alertController$RecycleListView2;
                    int i3 = b6Var.mIsSingleChoice ? e6Var.M : e6Var.N;
                    if (b6Var.mCursor != null) {
                        simpleCursorAdapter = new SimpleCursorAdapter(b6Var.mContext, i3, b6Var.mCursor, new String[]{b6Var.mLabelColumn}, new int[]{R.id.text1});
                    } else {
                        ListAdapter d6Var = b6Var.mAdapter;
                        if (d6Var == null) {
                            d6Var = new d6(b6Var.mContext, i3, R.id.text1, b6Var.mItems);
                        }
                        simpleCursorAdapter = d6Var;
                    }
                } else if (b6Var.mCursor == null) {
                    alertController$RecycleListView = alertController$RecycleListView2;
                    simpleCursorAdapter = new w5(b6Var, b6Var.mContext, e6Var.L, b6Var.mItems, alertController$RecycleListView);
                } else {
                    simpleCursorAdapter = new x5(b6Var, b6Var.mContext, b6Var.mCursor, alertController$RecycleListView2, e6Var);
                    alertController$RecycleListView = alertController$RecycleListView2;
                }
                e6Var.H = simpleCursorAdapter;
                e6Var.I = b6Var.mCheckedItem;
                if (b6Var.mOnClickListener != null) {
                    alertController$RecycleListView.setOnItemClickListener(new y5(b6Var, e6Var));
                } else if (b6Var.mOnCheckboxClickListener != null) {
                    alertController$RecycleListView.setOnItemClickListener(new z5(b6Var, alertController$RecycleListView, e6Var));
                }
                AdapterView.OnItemSelectedListener onItemSelectedListener = b6Var.mOnItemSelectedListener;
                if (onItemSelectedListener != null) {
                    alertController$RecycleListView.setOnItemSelectedListener(onItemSelectedListener);
                }
                if (b6Var.mIsSingleChoice) {
                    alertController$RecycleListView.setChoiceMode(1);
                } else if (b6Var.mIsMultiChoice) {
                    alertController$RecycleListView.setChoiceMode(2);
                }
                e6Var.g = alertController$RecycleListView;
            }
            View view2 = b6Var.mView;
            if (view2 == null) {
                int i4 = b6Var.mViewLayoutResId;
                if (i4 != 0) {
                    e6Var.h = null;
                    e6Var.i = i4;
                    e6Var.n = false;
                }
            } else if (b6Var.mViewSpacingSpecified) {
                int i5 = b6Var.mViewSpacingLeft;
                int i6 = b6Var.mViewSpacingTop;
                int i7 = b6Var.mViewSpacingRight;
                int i8 = b6Var.mViewSpacingBottom;
                e6Var.h = view2;
                e6Var.i = 0;
                e6Var.n = true;
                e6Var.j = i5;
                e6Var.k = i6;
                e6Var.l = i7;
                e6Var.m = i8;
            } else {
                e6Var.h = view2;
                e6Var.i = 0;
                e6Var.n = false;
            }
            alertDialog.setCancelable(b6Var.mCancelable);
            if (b6Var.mCancelable) {
                alertDialog.setCanceledOnTouchOutside(true);
            }
            alertDialog.setOnCancelListener(b6Var.mOnCancelListener);
            alertDialog.setOnDismissListener(b6Var.mOnDismissListener);
            DialogInterface.OnKeyListener onKeyListener = b6Var.mOnKeyListener;
            if (onKeyListener != null) {
                alertDialog.setOnKeyListener(onKeyListener);
            }
            return alertDialog;
        }

        public Context getContext() {
            return this.a.mContext;
        }

        public Builder setAdapter(ListAdapter listAdapter, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mAdapter = listAdapter;
            b6Var.mOnClickListener = onClickListener;
            return this;
        }

        public Builder setCancelable(boolean z) {
            this.a.mCancelable = z;
            return this;
        }

        public Builder setCursor(Cursor cursor, DialogInterface.OnClickListener onClickListener, String str) {
            b6 b6Var = this.a;
            b6Var.mCursor = cursor;
            b6Var.mLabelColumn = str;
            b6Var.mOnClickListener = onClickListener;
            return this;
        }

        public Builder setCustomTitle(View view) {
            this.a.mCustomTitleView = view;
            return this;
        }

        public Builder setIcon(int i) {
            this.a.mIconId = i;
            return this;
        }

        public Builder setIconAttribute(int i) {
            TypedValue typedValue = new TypedValue();
            b6 b6Var = this.a;
            b6Var.mContext.getTheme().resolveAttribute(i, typedValue, true);
            b6Var.mIconId = typedValue.resourceId;
            return this;
        }

        @Deprecated
        public Builder setInverseBackgroundForced(boolean z) {
            this.a.mForceInverseBackground = z;
            return this;
        }

        public Builder setItems(int i, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mItems = b6Var.mContext.getResources().getTextArray(i);
            b6Var.mOnClickListener = onClickListener;
            return this;
        }

        public Builder setMessage(int i) {
            b6 b6Var = this.a;
            b6Var.mMessage = b6Var.mContext.getText(i);
            return this;
        }

        public Builder setMultiChoiceItems(int i, boolean[] zArr, DialogInterface.OnMultiChoiceClickListener onMultiChoiceClickListener) {
            b6 b6Var = this.a;
            b6Var.mItems = b6Var.mContext.getResources().getTextArray(i);
            b6Var.mOnCheckboxClickListener = onMultiChoiceClickListener;
            b6Var.mCheckedItems = zArr;
            b6Var.mIsMultiChoice = true;
            return this;
        }

        public Builder setNegativeButton(int i, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mNegativeButtonText = b6Var.mContext.getText(i);
            b6Var.mNegativeButtonListener = onClickListener;
            return this;
        }

        public Builder setNegativeButtonIcon(Drawable drawable) {
            this.a.mNegativeButtonIcon = drawable;
            return this;
        }

        public Builder setNeutralButton(int i, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mNeutralButtonText = b6Var.mContext.getText(i);
            b6Var.mNeutralButtonListener = onClickListener;
            return this;
        }

        public Builder setNeutralButtonIcon(Drawable drawable) {
            this.a.mNeutralButtonIcon = drawable;
            return this;
        }

        public Builder setOnCancelListener(DialogInterface.OnCancelListener onCancelListener) {
            this.a.mOnCancelListener = onCancelListener;
            return this;
        }

        public Builder setOnDismissListener(DialogInterface.OnDismissListener onDismissListener) {
            this.a.mOnDismissListener = onDismissListener;
            return this;
        }

        public Builder setOnItemSelectedListener(AdapterView.OnItemSelectedListener onItemSelectedListener) {
            this.a.mOnItemSelectedListener = onItemSelectedListener;
            return this;
        }

        public Builder setOnKeyListener(DialogInterface.OnKeyListener onKeyListener) {
            this.a.mOnKeyListener = onKeyListener;
            return this;
        }

        public Builder setPositiveButton(int i, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mPositiveButtonText = b6Var.mContext.getText(i);
            b6Var.mPositiveButtonListener = onClickListener;
            return this;
        }

        public Builder setPositiveButtonIcon(Drawable drawable) {
            this.a.mPositiveButtonIcon = drawable;
            return this;
        }

        public Builder setRecycleOnMeasureEnabled(boolean z) {
            this.a.mRecycleOnMeasure = z;
            return this;
        }

        public Builder setSingleChoiceItems(int i, int i2, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mItems = b6Var.mContext.getResources().getTextArray(i);
            b6Var.mOnClickListener = onClickListener;
            b6Var.mCheckedItem = i2;
            b6Var.mIsSingleChoice = true;
            return this;
        }

        public Builder setTitle(int i) {
            b6 b6Var = this.a;
            b6Var.mTitle = b6Var.mContext.getText(i);
            return this;
        }

        @Deprecated
        public Builder setView(View view, int i, int i2, int i3, int i4) {
            b6 b6Var = this.a;
            b6Var.mView = view;
            b6Var.mViewLayoutResId = 0;
            b6Var.mViewSpacingSpecified = true;
            b6Var.mViewSpacingLeft = i;
            b6Var.mViewSpacingTop = i2;
            b6Var.mViewSpacingRight = i3;
            b6Var.mViewSpacingBottom = i4;
            return this;
        }

        public AlertDialog show() {
            AlertDialog alertDialogCreate = create();
            alertDialogCreate.show();
            return alertDialogCreate;
        }

        public Builder setIcon(Drawable drawable) {
            this.a.mIcon = drawable;
            return this;
        }

        public Builder setMessage(CharSequence charSequence) {
            this.a.mMessage = charSequence;
            return this;
        }

        public Builder setTitle(CharSequence charSequence) {
            this.a.mTitle = charSequence;
            return this;
        }

        public Builder setNegativeButton(CharSequence charSequence, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mNegativeButtonText = charSequence;
            b6Var.mNegativeButtonListener = onClickListener;
            return this;
        }

        public Builder setNeutralButton(CharSequence charSequence, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mNeutralButtonText = charSequence;
            b6Var.mNeutralButtonListener = onClickListener;
            return this;
        }

        public Builder setPositiveButton(CharSequence charSequence, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mPositiveButtonText = charSequence;
            b6Var.mPositiveButtonListener = onClickListener;
            return this;
        }

        public Builder setItems(CharSequence[] charSequenceArr, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mItems = charSequenceArr;
            b6Var.mOnClickListener = onClickListener;
            return this;
        }

        public Builder setView(View view) {
            b6 b6Var = this.a;
            b6Var.mView = view;
            b6Var.mViewLayoutResId = 0;
            b6Var.mViewSpacingSpecified = false;
            return this;
        }

        public Builder(Context context) {
            this(context, AlertDialog.c(context, 0));
        }

        public Builder setMultiChoiceItems(CharSequence[] charSequenceArr, boolean[] zArr, DialogInterface.OnMultiChoiceClickListener onMultiChoiceClickListener) {
            b6 b6Var = this.a;
            b6Var.mItems = charSequenceArr;
            b6Var.mOnCheckboxClickListener = onMultiChoiceClickListener;
            b6Var.mCheckedItems = zArr;
            b6Var.mIsMultiChoice = true;
            return this;
        }

        public Builder setSingleChoiceItems(Cursor cursor, int i, String str, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mCursor = cursor;
            b6Var.mOnClickListener = onClickListener;
            b6Var.mCheckedItem = i;
            b6Var.mLabelColumn = str;
            b6Var.mIsSingleChoice = true;
            return this;
        }

        public Builder setView(int i) {
            b6 b6Var = this.a;
            b6Var.mView = null;
            b6Var.mViewLayoutResId = i;
            b6Var.mViewSpacingSpecified = false;
            return this;
        }

        public Builder setMultiChoiceItems(Cursor cursor, String str, String str2, DialogInterface.OnMultiChoiceClickListener onMultiChoiceClickListener) {
            b6 b6Var = this.a;
            b6Var.mCursor = cursor;
            b6Var.mOnCheckboxClickListener = onMultiChoiceClickListener;
            b6Var.mIsCheckedColumn = str;
            b6Var.mLabelColumn = str2;
            b6Var.mIsMultiChoice = true;
            return this;
        }

        public Builder setSingleChoiceItems(CharSequence[] charSequenceArr, int i, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mItems = charSequenceArr;
            b6Var.mOnClickListener = onClickListener;
            b6Var.mCheckedItem = i;
            b6Var.mIsSingleChoice = true;
            return this;
        }

        public Builder setSingleChoiceItems(ListAdapter listAdapter, int i, DialogInterface.OnClickListener onClickListener) {
            b6 b6Var = this.a;
            b6Var.mAdapter = listAdapter;
            b6Var.mOnClickListener = onClickListener;
            b6Var.mCheckedItem = i;
            b6Var.mIsSingleChoice = true;
            return this;
        }
    }

    public void setButton(int i, CharSequence charSequence, DialogInterface.OnClickListener onClickListener) {
        this.d.c(i, charSequence, onClickListener, null, null);
    }

    public void setButton(int i, CharSequence charSequence, Drawable drawable, DialogInterface.OnClickListener onClickListener) {
        this.d.c(i, charSequence, onClickListener, null, drawable);
    }

    public void setView(View view) {
        e6 e6Var = this.d;
        e6Var.h = view;
        e6Var.i = 0;
        e6Var.n = false;
    }

    public AlertDialog(Context context) {
        this(context, 0);
    }

    public AlertDialog(Context context, boolean z, DialogInterface.OnCancelListener onCancelListener) {
        this(context, 0);
        setCancelable(z);
        setOnCancelListener(onCancelListener);
    }

    public void setIcon(int i) {
        this.d.d(i);
    }
}
