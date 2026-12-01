package defpackage;

import android.app.SearchableInfo;
import android.content.ComponentName;
import android.content.Context;
import android.content.pm.ActivityInfo;
import android.content.pm.PackageManager;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.database.Cursor;
import android.graphics.drawable.Drawable;
import android.net.Uri;
import android.os.Bundle;
import android.text.SpannableString;
import android.text.TextUtils;
import android.text.style.TextAppearanceSpan;
import android.util.Log;
import android.util.TypedValue;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ImageView;
import android.widget.TextView;
import androidx.appcompat.widget.SearchView;
import androidx.core.content.ContextCompat;
import androidx.cursoradapter.widget.CursorAdapter;
import java.io.FileNotFoundException;
import java.io.IOException;
import java.io.InputStream;
import java.util.List;
import java.util.WeakHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jz1 extends CursorAdapter implements View.OnClickListener {
    public static final /* synthetic */ int q = 0;
    public final int a;
    public final int b;
    public final LayoutInflater c;
    public final SearchView d;
    public final SearchableInfo e;
    public final Context f;
    public final WeakHashMap g;
    public final int h;
    public int i;
    public ColorStateList j;
    public int k;
    public int l;
    public int m;
    public int n;
    public int o;
    public int p;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public jz1(Context context, SearchView searchView, SearchableInfo searchableInfo, WeakHashMap weakHashMap) {
        super(context, (Cursor) null, true);
        int suggestionRowLayout = searchView.getSuggestionRowLayout();
        this.b = suggestionRowLayout;
        this.a = suggestionRowLayout;
        this.c = (LayoutInflater) context.getSystemService("layout_inflater");
        this.i = 1;
        this.k = -1;
        this.l = -1;
        this.m = -1;
        this.n = -1;
        this.o = -1;
        this.p = -1;
        this.d = searchView;
        this.e = searchableInfo;
        this.h = searchView.getSuggestionCommitIconResId();
        this.f = context;
        this.g = weakHashMap;
    }

    public static String d(Cursor cursor, int i) {
        if (i == -1) {
            return null;
        }
        try {
            return cursor.getString(i);
        } catch (Exception e) {
            Log.e("SuggestionsAdapter", "unexpected error retrieving valid column from cursor, did the remote process die?", e);
            return null;
        }
    }

    public final Drawable a(Uri uri) throws FileNotFoundException {
        int identifier;
        String authority = uri.getAuthority();
        if (TextUtils.isEmpty(authority)) {
            my1.n(uri, "No authority: ");
            return null;
        }
        try {
            Resources resourcesForApplication = this.f.getPackageManager().getResourcesForApplication(authority);
            List<String> pathSegments = uri.getPathSegments();
            if (pathSegments == null) {
                my1.n(uri, "No path: ");
                return null;
            }
            int size = pathSegments.size();
            if (size == 1) {
                try {
                    identifier = Integer.parseInt(pathSegments.get(0));
                } catch (NumberFormatException unused) {
                    my1.n(uri, "Single path segment is not a resource ID: ");
                    return null;
                }
            } else {
                if (size != 2) {
                    my1.n(uri, "More than two path segments: ");
                    return null;
                }
                identifier = resourcesForApplication.getIdentifier(pathSegments.get(1), pathSegments.get(0), authority);
            }
            if (identifier != 0) {
                return resourcesForApplication.getDrawable(identifier);
            }
            my1.n(uri, "No resource found for: ");
            return null;
        } catch (PackageManager.NameNotFoundException unused2) {
            my1.n(uri, "No package found for authority: ");
            return null;
        }
    }

    /* JADX WARN: Code duplicated, block: B:54:0x010c  */
    public final Drawable b(String str) {
        WeakHashMap weakHashMap = this.g;
        Context context = this.f;
        Drawable drawableA = null;
        if (str != null && !str.isEmpty() && !"0".equals(str)) {
            try {
                int i = Integer.parseInt(str);
                String str2 = "android.resource://" + context.getPackageName() + "/" + i;
                Drawable.ConstantState constantState = (Drawable.ConstantState) weakHashMap.get(str2);
                Drawable drawableNewDrawable = constantState == null ? null : constantState.newDrawable();
                if (drawableNewDrawable != null) {
                    return drawableNewDrawable;
                }
                Drawable drawable = ContextCompat.getDrawable(context, i);
                if (drawable != null) {
                    weakHashMap.put(str2, drawable.getConstantState());
                }
                return drawable;
            } catch (Resources.NotFoundException unused) {
                Log.w("SuggestionsAdapter", "Icon resource not found: ".concat(str));
                return null;
            } catch (NumberFormatException unused2) {
                Drawable.ConstantState constantState2 = (Drawable.ConstantState) weakHashMap.get(str);
                Drawable drawableNewDrawable2 = constantState2 == null ? null : constantState2.newDrawable();
                if (drawableNewDrawable2 != null) {
                    return drawableNewDrawable2;
                }
                Uri uri = Uri.parse(str);
                try {
                    if ("android.resource".equals(uri.getScheme())) {
                        try {
                            drawableA = a(uri);
                        } catch (Resources.NotFoundException unused3) {
                            throw new FileNotFoundException("Resource does not exist: " + uri);
                        }
                    } else {
                        InputStream inputStreamOpenInputStream = context.getContentResolver().openInputStream(uri);
                        if (inputStreamOpenInputStream == null) {
                            throw new FileNotFoundException("Failed to open " + uri);
                        }
                        try {
                            Drawable drawableCreateFromStream = Drawable.createFromStream(inputStreamOpenInputStream, null);
                            try {
                                inputStreamOpenInputStream.close();
                            } catch (IOException e) {
                                Log.e("SuggestionsAdapter", "Error closing icon stream for " + uri, e);
                            }
                            drawableA = drawableCreateFromStream;
                        } catch (Throwable th) {
                            try {
                                inputStreamOpenInputStream.close();
                            } catch (IOException e2) {
                                Log.e("SuggestionsAdapter", "Error closing icon stream for " + uri, e2);
                            }
                            throw th;
                        }
                    }
                } catch (FileNotFoundException e3) {
                    Log.w("SuggestionsAdapter", "Icon not found: " + uri + ", " + e3.getMessage());
                    if (drawableA != null) {
                        weakHashMap.put(str, drawableA.getConstantState());
                    }
                    return drawableA;
                }
                if (drawableA != null) {
                    weakHashMap.put(str, drawableA.getConstantState());
                }
            }
        }
        return drawableA;
    }

    @Override // androidx.cursoradapter.widget.CursorAdapter
    public final void bindView(View view, Context context, Cursor cursor) {
        Drawable drawableB;
        CharSequence charSequenceD;
        iz1 iz1Var = (iz1) view.getTag();
        int i = this.p;
        int i2 = i != -1 ? cursor.getInt(i) : 0;
        if (iz1Var.mText1 != null) {
            String strD = d(cursor, this.k);
            TextView textView = iz1Var.mText1;
            textView.setText(strD);
            if (TextUtils.isEmpty(strD)) {
                textView.setVisibility(8);
            } else {
                textView.setVisibility(0);
            }
        }
        TextView textView2 = iz1Var.mText2;
        Context context2 = this.f;
        if (textView2 != null) {
            String strD2 = d(cursor, this.m);
            if (strD2 != null) {
                if (this.j == null) {
                    TypedValue typedValue = new TypedValue();
                    context2.getTheme().resolveAttribute(of1.textColorSearchUrl, typedValue, true);
                    this.j = context2.getResources().getColorStateList(typedValue.resourceId);
                }
                SpannableString spannableString = new SpannableString(strD2);
                spannableString.setSpan(new TextAppearanceSpan(null, 0, 0, this.j, null), 0, strD2.length(), 33);
                charSequenceD = spannableString;
            } else {
                charSequenceD = d(cursor, this.l);
            }
            boolean zIsEmpty = TextUtils.isEmpty(charSequenceD);
            TextView textView3 = iz1Var.mText1;
            if (zIsEmpty) {
                if (textView3 != null) {
                    textView3.setSingleLine(false);
                    iz1Var.mText1.setMaxLines(2);
                }
            } else if (textView3 != null) {
                textView3.setSingleLine(true);
                iz1Var.mText1.setMaxLines(1);
            }
            TextView textView4 = iz1Var.mText2;
            textView4.setText(charSequenceD);
            if (TextUtils.isEmpty(charSequenceD)) {
                textView4.setVisibility(8);
            } else {
                textView4.setVisibility(0);
            }
        }
        ImageView imageView = iz1Var.mIcon1;
        if (imageView != null) {
            int i3 = this.n;
            if (i3 == -1) {
                drawableB = null;
            } else {
                drawableB = b(cursor.getString(i3));
                if (drawableB == null) {
                    ComponentName searchActivity = this.e.getSearchActivity();
                    String strFlattenToShortString = searchActivity.flattenToShortString();
                    WeakHashMap weakHashMap = this.g;
                    if (weakHashMap.containsKey(strFlattenToShortString)) {
                        Drawable.ConstantState constantState = (Drawable.ConstantState) weakHashMap.get(strFlattenToShortString);
                        drawableB = constantState == null ? null : constantState.newDrawable(context2.getResources());
                    } else {
                        PackageManager packageManager = context2.getPackageManager();
                        try {
                            ActivityInfo activityInfo = packageManager.getActivityInfo(searchActivity, 128);
                            int iconResource = activityInfo.getIconResource();
                            if (iconResource != 0) {
                                Drawable drawable = packageManager.getDrawable(searchActivity.getPackageName(), iconResource, activityInfo.applicationInfo);
                                if (drawable == null) {
                                    StringBuilder sbT = b2.t(iconResource, "Invalid icon resource ", " for ");
                                    sbT.append(searchActivity.flattenToShortString());
                                    Log.w("SuggestionsAdapter", sbT.toString());
                                    drawableB = null;
                                } else {
                                    drawableB = drawable;
                                }
                            } else {
                                drawableB = null;
                            }
                        } catch (PackageManager.NameNotFoundException e) {
                            Log.w("SuggestionsAdapter", e.toString());
                        }
                        weakHashMap.put(strFlattenToShortString, drawableB == null ? null : drawableB.getConstantState());
                    }
                    if (drawableB == null) {
                        drawableB = context2.getPackageManager().getDefaultActivityIcon();
                    }
                }
            }
            imageView.setImageDrawable(drawableB);
            if (drawableB == null) {
                imageView.setVisibility(4);
            } else {
                imageView.setVisibility(0);
                drawableB.setVisible(false, false);
                drawableB.setVisible(true, false);
            }
        }
        ImageView imageView2 = iz1Var.mIcon2;
        if (imageView2 != null) {
            int i4 = this.o;
            Drawable drawableB2 = i4 == -1 ? null : b(cursor.getString(i4));
            imageView2.setImageDrawable(drawableB2);
            if (drawableB2 == null) {
                imageView2.setVisibility(8);
            } else {
                imageView2.setVisibility(0);
                drawableB2.setVisible(false, false);
                drawableB2.setVisible(true, false);
            }
        }
        int i5 = this.i;
        if (i5 != 2 && (i5 != 1 || (i2 & 1) == 0)) {
            iz1Var.mIconRefine.setVisibility(8);
            return;
        }
        iz1Var.mIconRefine.setVisibility(0);
        iz1Var.mIconRefine.setTag(iz1Var.mText1.getText());
        iz1Var.mIconRefine.setOnClickListener(this);
    }

    public final Cursor c(SearchableInfo searchableInfo, String str) {
        String suggestAuthority;
        String[] strArr = null;
        if (searchableInfo == null || (suggestAuthority = searchableInfo.getSuggestAuthority()) == null) {
            return null;
        }
        Uri.Builder builderFragment = new Uri.Builder().scheme("content").authority(suggestAuthority).query("").fragment("");
        String suggestPath = searchableInfo.getSuggestPath();
        if (suggestPath != null) {
            builderFragment.appendEncodedPath(suggestPath);
        }
        builderFragment.appendPath("search_suggest_query");
        String suggestSelection = searchableInfo.getSuggestSelection();
        if (suggestSelection != null) {
            strArr = new String[]{str};
        } else {
            builderFragment.appendPath(str);
        }
        String[] strArr2 = strArr;
        builderFragment.appendQueryParameter("limit", String.valueOf(50));
        return this.f.getContentResolver().query(builderFragment.build(), null, suggestSelection, strArr2, null);
    }

    @Override // androidx.cursoradapter.widget.CursorAdapter, defpackage.zt
    public final void changeCursor(Cursor cursor) {
        try {
            super.changeCursor(cursor);
            if (cursor != null) {
                this.k = cursor.getColumnIndex("suggest_text_1");
                this.l = cursor.getColumnIndex("suggest_text_2");
                this.m = cursor.getColumnIndex("suggest_text_2_url");
                this.n = cursor.getColumnIndex("suggest_icon_1");
                this.o = cursor.getColumnIndex("suggest_icon_2");
                this.p = cursor.getColumnIndex("suggest_flags");
            }
        } catch (Exception e) {
            Log.e("SuggestionsAdapter", "error changing cursor and caching columns", e);
        }
    }

    @Override // androidx.cursoradapter.widget.CursorAdapter, defpackage.zt
    public final CharSequence convertToString(Cursor cursor) {
        String strD;
        String strD2;
        if (cursor == null) {
            return null;
        }
        String strD3 = d(cursor, cursor.getColumnIndex("suggest_intent_query"));
        if (strD3 != null) {
            return strD3;
        }
        SearchableInfo searchableInfo = this.e;
        if (searchableInfo.shouldRewriteQueryFromData() && (strD2 = d(cursor, cursor.getColumnIndex("suggest_intent_data"))) != null) {
            return strD2;
        }
        if (!searchableInfo.shouldRewriteQueryFromText() || (strD = d(cursor, cursor.getColumnIndex("suggest_text_1"))) == null) {
            return null;
        }
        return strD;
    }

    @Override // androidx.cursoradapter.widget.CursorAdapter, android.widget.BaseAdapter, android.widget.SpinnerAdapter
    public final View getDropDownView(int i, View view, ViewGroup viewGroup) {
        try {
            return super.getDropDownView(i, view, viewGroup);
        } catch (RuntimeException e) {
            Log.w("SuggestionsAdapter", "Search suggestions cursor threw exception.", e);
            View viewNewDropDownView = newDropDownView(this.f, getCursor(), viewGroup);
            if (viewNewDropDownView != null) {
                ((iz1) viewNewDropDownView.getTag()).mText1.setText(e.toString());
            }
            return viewNewDropDownView;
        }
    }

    @Override // androidx.cursoradapter.widget.CursorAdapter, android.widget.Adapter
    public final View getView(int i, View view, ViewGroup viewGroup) {
        try {
            return super.getView(i, view, viewGroup);
        } catch (RuntimeException e) {
            Log.w("SuggestionsAdapter", "Search suggestions cursor threw exception.", e);
            View viewNewView = newView(this.f, getCursor(), viewGroup);
            ((iz1) viewNewView.getTag()).mText1.setText(e.toString());
            return viewNewView;
        }
    }

    @Override // androidx.cursoradapter.widget.CursorAdapter
    public final View newDropDownView(Context context, Cursor cursor, ViewGroup viewGroup) {
        return this.c.inflate(this.b, viewGroup, false);
    }

    @Override // androidx.cursoradapter.widget.CursorAdapter
    public final View newView(Context context, Cursor cursor, ViewGroup viewGroup) {
        View viewInflate = this.c.inflate(this.a, viewGroup, false);
        viewInflate.setTag(new iz1(viewInflate));
        ((ImageView) viewInflate.findViewById(rg1.edit_query)).setImageResource(this.h);
        return viewInflate;
    }

    @Override // android.widget.BaseAdapter
    public final void notifyDataSetChanged() {
        super.notifyDataSetChanged();
        Cursor cursor = getCursor();
        Bundle extras = cursor != null ? cursor.getExtras() : null;
        if (extras != null) {
            extras.getBoolean("in_progress");
        }
    }

    @Override // android.widget.BaseAdapter
    public final void notifyDataSetInvalidated() {
        super.notifyDataSetInvalidated();
        Cursor cursor = getCursor();
        Bundle extras = cursor != null ? cursor.getExtras() : null;
        if (extras != null) {
            extras.getBoolean("in_progress");
        }
    }

    @Override // android.view.View.OnClickListener
    public final void onClick(View view) {
        Object tag = view.getTag();
        if (tag instanceof CharSequence) {
            this.d.onQueryRefine((CharSequence) tag);
        }
    }

    @Override // androidx.cursoradapter.widget.CursorAdapter, defpackage.zt
    public final Cursor runQueryOnBackgroundThread(CharSequence charSequence) {
        String string = charSequence == null ? "" : charSequence.toString();
        SearchView searchView = this.d;
        if (searchView.getVisibility() == 0 && searchView.getWindowVisibility() == 0) {
            try {
                Cursor cursorC = c(this.e, string);
                if (cursorC != null) {
                    cursorC.getCount();
                    return cursorC;
                }
            } catch (RuntimeException e) {
                Log.w("SuggestionsAdapter", "Search suggestions query threw an exception.", e);
            }
        }
        return null;
    }
}
