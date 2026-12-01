package androidx.appcompat.app;

import android.graphics.drawable.Drawable;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import androidx.appcompat.content.res.AppCompatResources;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h extends ActionBar.Tab {
    public ActionBar.TabListener a;
    public Object b;
    public Drawable c;
    public CharSequence d;
    public CharSequence e;
    public int f = -1;
    public View g;
    public final /* synthetic */ i h;

    public h(i iVar) {
        this.h = iVar;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final CharSequence getContentDescription() {
        return this.e;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final View getCustomView() {
        return this.g;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final Drawable getIcon() {
        return this.c;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final int getPosition() {
        return this.f;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final Object getTag() {
        return this.b;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final CharSequence getText() {
        return this.d;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final void select() {
        this.h.selectTab(this);
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final ActionBar.Tab setContentDescription(int i) {
        setContentDescription(this.h.a.getResources().getText(i));
        return this;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final ActionBar.Tab setCustomView(int i) {
        setCustomView(LayoutInflater.from(this.h.getThemedContext()).inflate(i, (ViewGroup) null));
        return this;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final ActionBar.Tab setIcon(Drawable drawable) {
        this.c = drawable;
        int i = this.f;
        if (i >= 0) {
            this.h.i.updateTab(i);
        }
        return this;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final ActionBar.Tab setTabListener(ActionBar.TabListener tabListener) {
        this.a = tabListener;
        return this;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final ActionBar.Tab setTag(Object obj) {
        this.b = obj;
        return this;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final ActionBar.Tab setText(int i) {
        setText(this.h.a.getResources().getText(i));
        return this;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final ActionBar.Tab setIcon(int i) {
        setIcon(AppCompatResources.getDrawable(this.h.a, i));
        return this;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final ActionBar.Tab setContentDescription(CharSequence charSequence) {
        this.e = charSequence;
        int i = this.f;
        if (i >= 0) {
            this.h.i.updateTab(i);
        }
        return this;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final ActionBar.Tab setText(CharSequence charSequence) {
        this.d = charSequence;
        int i = this.f;
        if (i >= 0) {
            this.h.i.updateTab(i);
        }
        return this;
    }

    @Override // androidx.appcompat.app.ActionBar.Tab
    public final ActionBar.Tab setCustomView(View view) {
        this.g = view;
        int i = this.f;
        if (i >= 0) {
            this.h.i.updateTab(i);
        }
        return this;
    }
}
