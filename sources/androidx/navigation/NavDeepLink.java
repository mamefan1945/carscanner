package androidx.navigation;

import android.net.Uri;
import android.os.Bundle;
import androidx.navigation.NavDeepLink;
import defpackage.ah2;
import defpackage.ao;
import defpackage.ap;
import defpackage.b2;
import defpackage.bz1;
import defpackage.dr0;
import defpackage.fk1;
import defpackage.gk1;
import defpackage.im0;
import defpackage.j02;
import defpackage.l41;
import defpackage.n31;
import defpackage.nr2;
import defpackage.o31;
import defpackage.p5;
import defpackage.ty1;
import defpackage.uo;
import defpackage.vo;
import defpackage.vq0;
import defpackage.w82;
import defpackage.wf;
import defpackage.wo;
import defpackage.y40;
import defpackage.yv0;
import defpackage.z40;
import defpackage.z91;
import defpackage.zv0;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collection;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.ListIterator;
import java.util.Map;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NavDeepLink {
    public static final gk1 q = new gk1("^[a-zA-Z]+[+\\w\\-.]*:");
    public static final gk1 r = new gk1("\\{(.+?)\\}");
    public static final gk1 s = new gk1("http[s]?://");
    public static final gk1 t = new gk1(".*");
    public static final gk1 u = new gk1("([^/]*?|)");
    public static final gk1 v = new gk1("^[^?#]+\\?([^#]*).*");
    public final String a;
    public final String b;
    public final String c;
    public final ArrayList d;
    public final String e;
    public final j02 f;
    public final j02 g;
    public final vq0 h;
    public boolean i;
    public final vq0 j;
    public final vq0 k;
    public final vq0 l;
    public final j02 m;
    public final String n;
    public final j02 o;
    public final boolean p;

    public NavDeepLink(String str, String str2, String str3) {
        List listH;
        List listM;
        this.a = str;
        this.b = str2;
        this.c = str3;
        ArrayList arrayList = new ArrayList();
        this.d = arrayList;
        final byte b = 0;
        this.f = new j02(new Function0(this) { // from class: m31
            public final /* synthetic */ NavDeepLink b;

            {
                this.b = this;
            }

            /* JADX WARN: Code duplicated, block: B:62:0x019d  */
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                boolean z;
                List list;
                byte b2 = b;
                NavDeepLink navDeepLink = this.b;
                switch (b2) {
                    case 0:
                        String str4 = navDeepLink.e;
                        if (str4 != null) {
                            return new gk1(str4, hk1.IGNORE_CASE);
                        }
                        return null;
                    case 1:
                        String str5 = navDeepLink.a;
                        if (str5 != null) {
                            gk1 gk1Var = NavDeepLink.v;
                            gk1Var.getClass();
                            z = gk1Var.a.matcher(str5).matches();
                        }
                        return Boolean.valueOf(z);
                    case 2:
                        gk1 gk1Var2 = NavDeepLink.q;
                        String str6 = navDeepLink.a;
                        LinkedHashMap linkedHashMap = new LinkedHashMap();
                        if (((Boolean) navDeepLink.g.getValue()).booleanValue()) {
                            l41 l41Var = l41.INSTANCE;
                            str6.getClass();
                            l41Var.getClass();
                            Uri uri = Uri.parse(str6);
                            uri.getClass();
                            for (String str7 : uri.getQueryParameterNames()) {
                                StringBuilder sb = new StringBuilder();
                                List<String> queryParameters = uri.getQueryParameters(str7);
                                if (queryParameters.size() > 1) {
                                    jj1.j("Query parameter ", str7, " must only be present once in ", str6, ". To support repeated query parameters, use an array type for your argument and the pattern provided in your URI will be used to parse each query parameter instance.");
                                    return null;
                                }
                                String str8 = (String) uo.H(queryParameters);
                                if (str8 == null) {
                                    navDeepLink.i = true;
                                    str8 = str7;
                                }
                                gk1 gk1Var3 = NavDeepLink.r;
                                gk1Var3.getClass();
                                str8.getClass();
                                Matcher matcher = gk1Var3.a.matcher(str8);
                                matcher.getClass();
                                o31 o31Var = new o31();
                                int i = 0;
                                for (ao aoVar = !matcher.find(0) ? null : new ao(matcher, str8); aoVar != null; aoVar = aoVar.o()) {
                                    yv0 yv0VarE = ((zv0) aoVar.d).e(1);
                                    yv0VarE.getClass();
                                    o31Var.b.add(yv0VarE.a);
                                    if (aoVar.n().a > i) {
                                        String strSubstring = str8.substring(i, aoVar.n().a);
                                        gk1.Companion.getClass();
                                        String strQuote = Pattern.quote(strSubstring);
                                        strQuote.getClass();
                                        sb.append(strQuote);
                                    }
                                    sb.append("([\\s\\S]+?)?");
                                    i = aoVar.n().b + 1;
                                }
                                if (i < str8.length()) {
                                    fk1 fk1Var = gk1.Companion;
                                    String strSubstring2 = str8.substring(i);
                                    fk1Var.getClass();
                                    String strQuote2 = Pattern.quote(strSubstring2);
                                    strQuote2.getClass();
                                    sb.append(strQuote2);
                                }
                                sb.append("$");
                                o31Var.a = NavDeepLink.f(sb.toString());
                                linkedHashMap.put(str7, o31Var);
                            }
                        }
                        return linkedHashMap;
                    case 3:
                        gk1 gk1Var4 = NavDeepLink.q;
                        String str9 = navDeepLink.a;
                        if (str9 == null) {
                            return null;
                        }
                        l41.INSTANCE.getClass();
                        Uri uri2 = Uri.parse(str9);
                        uri2.getClass();
                        if (uri2.getFragment() == null) {
                            return null;
                        }
                        ArrayList arrayList2 = new ArrayList();
                        Uri uri3 = Uri.parse(str9);
                        uri3.getClass();
                        String fragment = uri3.getFragment();
                        StringBuilder sb2 = new StringBuilder();
                        fragment.getClass();
                        NavDeepLink.a(fragment, arrayList2, sb2);
                        return new z91(arrayList2, sb2.toString());
                    case 4:
                        gk1 gk1Var5 = NavDeepLink.q;
                        z91 z91Var = (z91) navDeepLink.j.getValue();
                        return (z91Var == null || (list = (List) z91Var.a) == null) ? new ArrayList() : list;
                    case 5:
                        gk1 gk1Var6 = NavDeepLink.q;
                        z91 z91Var2 = (z91) navDeepLink.j.getValue();
                        if (z91Var2 != null) {
                            return (String) z91Var2.b;
                        }
                        return null;
                    case 6:
                        String str10 = (String) navDeepLink.l.getValue();
                        if (str10 != null) {
                            return new gk1(str10, hk1.IGNORE_CASE);
                        }
                        return null;
                    default:
                        String str11 = navDeepLink.n;
                        if (str11 != null) {
                            return new gk1(str11);
                        }
                        return null;
                }
            }
        });
        final byte b2 = 1;
        this.g = new j02(new Function0(this) { // from class: m31
            public final /* synthetic */ NavDeepLink b;

            {
                this.b = this;
            }

            /* JADX WARN: Code duplicated, block: B:62:0x019d  */
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                boolean z;
                List list;
                byte b3 = b2;
                NavDeepLink navDeepLink = this.b;
                switch (b3) {
                    case 0:
                        String str4 = navDeepLink.e;
                        if (str4 != null) {
                            return new gk1(str4, hk1.IGNORE_CASE);
                        }
                        return null;
                    case 1:
                        String str5 = navDeepLink.a;
                        if (str5 != null) {
                            gk1 gk1Var = NavDeepLink.v;
                            gk1Var.getClass();
                            z = gk1Var.a.matcher(str5).matches();
                        }
                        return Boolean.valueOf(z);
                    case 2:
                        gk1 gk1Var2 = NavDeepLink.q;
                        String str6 = navDeepLink.a;
                        LinkedHashMap linkedHashMap = new LinkedHashMap();
                        if (((Boolean) navDeepLink.g.getValue()).booleanValue()) {
                            l41 l41Var = l41.INSTANCE;
                            str6.getClass();
                            l41Var.getClass();
                            Uri uri = Uri.parse(str6);
                            uri.getClass();
                            for (String str7 : uri.getQueryParameterNames()) {
                                StringBuilder sb = new StringBuilder();
                                List<String> queryParameters = uri.getQueryParameters(str7);
                                if (queryParameters.size() > 1) {
                                    jj1.j("Query parameter ", str7, " must only be present once in ", str6, ". To support repeated query parameters, use an array type for your argument and the pattern provided in your URI will be used to parse each query parameter instance.");
                                    return null;
                                }
                                String str8 = (String) uo.H(queryParameters);
                                if (str8 == null) {
                                    navDeepLink.i = true;
                                    str8 = str7;
                                }
                                gk1 gk1Var3 = NavDeepLink.r;
                                gk1Var3.getClass();
                                str8.getClass();
                                Matcher matcher = gk1Var3.a.matcher(str8);
                                matcher.getClass();
                                o31 o31Var = new o31();
                                int i = 0;
                                for (ao aoVar = !matcher.find(0) ? null : new ao(matcher, str8); aoVar != null; aoVar = aoVar.o()) {
                                    yv0 yv0VarE = ((zv0) aoVar.d).e(1);
                                    yv0VarE.getClass();
                                    o31Var.b.add(yv0VarE.a);
                                    if (aoVar.n().a > i) {
                                        String strSubstring = str8.substring(i, aoVar.n().a);
                                        gk1.Companion.getClass();
                                        String strQuote = Pattern.quote(strSubstring);
                                        strQuote.getClass();
                                        sb.append(strQuote);
                                    }
                                    sb.append("([\\s\\S]+?)?");
                                    i = aoVar.n().b + 1;
                                }
                                if (i < str8.length()) {
                                    fk1 fk1Var = gk1.Companion;
                                    String strSubstring2 = str8.substring(i);
                                    fk1Var.getClass();
                                    String strQuote2 = Pattern.quote(strSubstring2);
                                    strQuote2.getClass();
                                    sb.append(strQuote2);
                                }
                                sb.append("$");
                                o31Var.a = NavDeepLink.f(sb.toString());
                                linkedHashMap.put(str7, o31Var);
                            }
                        }
                        return linkedHashMap;
                    case 3:
                        gk1 gk1Var4 = NavDeepLink.q;
                        String str9 = navDeepLink.a;
                        if (str9 == null) {
                            return null;
                        }
                        l41.INSTANCE.getClass();
                        Uri uri2 = Uri.parse(str9);
                        uri2.getClass();
                        if (uri2.getFragment() == null) {
                            return null;
                        }
                        ArrayList arrayList2 = new ArrayList();
                        Uri uri3 = Uri.parse(str9);
                        uri3.getClass();
                        String fragment = uri3.getFragment();
                        StringBuilder sb2 = new StringBuilder();
                        fragment.getClass();
                        NavDeepLink.a(fragment, arrayList2, sb2);
                        return new z91(arrayList2, sb2.toString());
                    case 4:
                        gk1 gk1Var5 = NavDeepLink.q;
                        z91 z91Var = (z91) navDeepLink.j.getValue();
                        return (z91Var == null || (list = (List) z91Var.a) == null) ? new ArrayList() : list;
                    case 5:
                        gk1 gk1Var6 = NavDeepLink.q;
                        z91 z91Var2 = (z91) navDeepLink.j.getValue();
                        if (z91Var2 != null) {
                            return (String) z91Var2.b;
                        }
                        return null;
                    case 6:
                        String str10 = (String) navDeepLink.l.getValue();
                        if (str10 != null) {
                            return new gk1(str10, hk1.IGNORE_CASE);
                        }
                        return null;
                    default:
                        String str11 = navDeepLink.n;
                        if (str11 != null) {
                            return new gk1(str11);
                        }
                        return null;
                }
            }
        });
        dr0 dr0Var = dr0.NONE;
        final byte b3 = 2;
        this.h = nr2.f(dr0Var, new Function0(this) { // from class: m31
            public final /* synthetic */ NavDeepLink b;

            {
                this.b = this;
            }

            /* JADX WARN: Code duplicated, block: B:62:0x019d  */
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                boolean z;
                List list;
                byte b4 = b3;
                NavDeepLink navDeepLink = this.b;
                switch (b4) {
                    case 0:
                        String str4 = navDeepLink.e;
                        if (str4 != null) {
                            return new gk1(str4, hk1.IGNORE_CASE);
                        }
                        return null;
                    case 1:
                        String str5 = navDeepLink.a;
                        if (str5 != null) {
                            gk1 gk1Var = NavDeepLink.v;
                            gk1Var.getClass();
                            z = gk1Var.a.matcher(str5).matches();
                        }
                        return Boolean.valueOf(z);
                    case 2:
                        gk1 gk1Var2 = NavDeepLink.q;
                        String str6 = navDeepLink.a;
                        LinkedHashMap linkedHashMap = new LinkedHashMap();
                        if (((Boolean) navDeepLink.g.getValue()).booleanValue()) {
                            l41 l41Var = l41.INSTANCE;
                            str6.getClass();
                            l41Var.getClass();
                            Uri uri = Uri.parse(str6);
                            uri.getClass();
                            for (String str7 : uri.getQueryParameterNames()) {
                                StringBuilder sb = new StringBuilder();
                                List<String> queryParameters = uri.getQueryParameters(str7);
                                if (queryParameters.size() > 1) {
                                    jj1.j("Query parameter ", str7, " must only be present once in ", str6, ". To support repeated query parameters, use an array type for your argument and the pattern provided in your URI will be used to parse each query parameter instance.");
                                    return null;
                                }
                                String str8 = (String) uo.H(queryParameters);
                                if (str8 == null) {
                                    navDeepLink.i = true;
                                    str8 = str7;
                                }
                                gk1 gk1Var3 = NavDeepLink.r;
                                gk1Var3.getClass();
                                str8.getClass();
                                Matcher matcher = gk1Var3.a.matcher(str8);
                                matcher.getClass();
                                o31 o31Var = new o31();
                                int i = 0;
                                for (ao aoVar = !matcher.find(0) ? null : new ao(matcher, str8); aoVar != null; aoVar = aoVar.o()) {
                                    yv0 yv0VarE = ((zv0) aoVar.d).e(1);
                                    yv0VarE.getClass();
                                    o31Var.b.add(yv0VarE.a);
                                    if (aoVar.n().a > i) {
                                        String strSubstring = str8.substring(i, aoVar.n().a);
                                        gk1.Companion.getClass();
                                        String strQuote = Pattern.quote(strSubstring);
                                        strQuote.getClass();
                                        sb.append(strQuote);
                                    }
                                    sb.append("([\\s\\S]+?)?");
                                    i = aoVar.n().b + 1;
                                }
                                if (i < str8.length()) {
                                    fk1 fk1Var = gk1.Companion;
                                    String strSubstring2 = str8.substring(i);
                                    fk1Var.getClass();
                                    String strQuote2 = Pattern.quote(strSubstring2);
                                    strQuote2.getClass();
                                    sb.append(strQuote2);
                                }
                                sb.append("$");
                                o31Var.a = NavDeepLink.f(sb.toString());
                                linkedHashMap.put(str7, o31Var);
                            }
                        }
                        return linkedHashMap;
                    case 3:
                        gk1 gk1Var4 = NavDeepLink.q;
                        String str9 = navDeepLink.a;
                        if (str9 == null) {
                            return null;
                        }
                        l41.INSTANCE.getClass();
                        Uri uri2 = Uri.parse(str9);
                        uri2.getClass();
                        if (uri2.getFragment() == null) {
                            return null;
                        }
                        ArrayList arrayList2 = new ArrayList();
                        Uri uri3 = Uri.parse(str9);
                        uri3.getClass();
                        String fragment = uri3.getFragment();
                        StringBuilder sb2 = new StringBuilder();
                        fragment.getClass();
                        NavDeepLink.a(fragment, arrayList2, sb2);
                        return new z91(arrayList2, sb2.toString());
                    case 4:
                        gk1 gk1Var5 = NavDeepLink.q;
                        z91 z91Var = (z91) navDeepLink.j.getValue();
                        return (z91Var == null || (list = (List) z91Var.a) == null) ? new ArrayList() : list;
                    case 5:
                        gk1 gk1Var6 = NavDeepLink.q;
                        z91 z91Var2 = (z91) navDeepLink.j.getValue();
                        if (z91Var2 != null) {
                            return (String) z91Var2.b;
                        }
                        return null;
                    case 6:
                        String str10 = (String) navDeepLink.l.getValue();
                        if (str10 != null) {
                            return new gk1(str10, hk1.IGNORE_CASE);
                        }
                        return null;
                    default:
                        String str11 = navDeepLink.n;
                        if (str11 != null) {
                            return new gk1(str11);
                        }
                        return null;
                }
            }
        });
        final byte b4 = 3;
        this.j = nr2.f(dr0Var, new Function0(this) { // from class: m31
            public final /* synthetic */ NavDeepLink b;

            {
                this.b = this;
            }

            /* JADX WARN: Code duplicated, block: B:62:0x019d  */
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                boolean z;
                List list;
                byte b5 = b4;
                NavDeepLink navDeepLink = this.b;
                switch (b5) {
                    case 0:
                        String str4 = navDeepLink.e;
                        if (str4 != null) {
                            return new gk1(str4, hk1.IGNORE_CASE);
                        }
                        return null;
                    case 1:
                        String str5 = navDeepLink.a;
                        if (str5 != null) {
                            gk1 gk1Var = NavDeepLink.v;
                            gk1Var.getClass();
                            z = gk1Var.a.matcher(str5).matches();
                        }
                        return Boolean.valueOf(z);
                    case 2:
                        gk1 gk1Var2 = NavDeepLink.q;
                        String str6 = navDeepLink.a;
                        LinkedHashMap linkedHashMap = new LinkedHashMap();
                        if (((Boolean) navDeepLink.g.getValue()).booleanValue()) {
                            l41 l41Var = l41.INSTANCE;
                            str6.getClass();
                            l41Var.getClass();
                            Uri uri = Uri.parse(str6);
                            uri.getClass();
                            for (String str7 : uri.getQueryParameterNames()) {
                                StringBuilder sb = new StringBuilder();
                                List<String> queryParameters = uri.getQueryParameters(str7);
                                if (queryParameters.size() > 1) {
                                    jj1.j("Query parameter ", str7, " must only be present once in ", str6, ". To support repeated query parameters, use an array type for your argument and the pattern provided in your URI will be used to parse each query parameter instance.");
                                    return null;
                                }
                                String str8 = (String) uo.H(queryParameters);
                                if (str8 == null) {
                                    navDeepLink.i = true;
                                    str8 = str7;
                                }
                                gk1 gk1Var3 = NavDeepLink.r;
                                gk1Var3.getClass();
                                str8.getClass();
                                Matcher matcher = gk1Var3.a.matcher(str8);
                                matcher.getClass();
                                o31 o31Var = new o31();
                                int i = 0;
                                for (ao aoVar = !matcher.find(0) ? null : new ao(matcher, str8); aoVar != null; aoVar = aoVar.o()) {
                                    yv0 yv0VarE = ((zv0) aoVar.d).e(1);
                                    yv0VarE.getClass();
                                    o31Var.b.add(yv0VarE.a);
                                    if (aoVar.n().a > i) {
                                        String strSubstring = str8.substring(i, aoVar.n().a);
                                        gk1.Companion.getClass();
                                        String strQuote = Pattern.quote(strSubstring);
                                        strQuote.getClass();
                                        sb.append(strQuote);
                                    }
                                    sb.append("([\\s\\S]+?)?");
                                    i = aoVar.n().b + 1;
                                }
                                if (i < str8.length()) {
                                    fk1 fk1Var = gk1.Companion;
                                    String strSubstring2 = str8.substring(i);
                                    fk1Var.getClass();
                                    String strQuote2 = Pattern.quote(strSubstring2);
                                    strQuote2.getClass();
                                    sb.append(strQuote2);
                                }
                                sb.append("$");
                                o31Var.a = NavDeepLink.f(sb.toString());
                                linkedHashMap.put(str7, o31Var);
                            }
                        }
                        return linkedHashMap;
                    case 3:
                        gk1 gk1Var4 = NavDeepLink.q;
                        String str9 = navDeepLink.a;
                        if (str9 == null) {
                            return null;
                        }
                        l41.INSTANCE.getClass();
                        Uri uri2 = Uri.parse(str9);
                        uri2.getClass();
                        if (uri2.getFragment() == null) {
                            return null;
                        }
                        ArrayList arrayList2 = new ArrayList();
                        Uri uri3 = Uri.parse(str9);
                        uri3.getClass();
                        String fragment = uri3.getFragment();
                        StringBuilder sb2 = new StringBuilder();
                        fragment.getClass();
                        NavDeepLink.a(fragment, arrayList2, sb2);
                        return new z91(arrayList2, sb2.toString());
                    case 4:
                        gk1 gk1Var5 = NavDeepLink.q;
                        z91 z91Var = (z91) navDeepLink.j.getValue();
                        return (z91Var == null || (list = (List) z91Var.a) == null) ? new ArrayList() : list;
                    case 5:
                        gk1 gk1Var6 = NavDeepLink.q;
                        z91 z91Var2 = (z91) navDeepLink.j.getValue();
                        if (z91Var2 != null) {
                            return (String) z91Var2.b;
                        }
                        return null;
                    case 6:
                        String str10 = (String) navDeepLink.l.getValue();
                        if (str10 != null) {
                            return new gk1(str10, hk1.IGNORE_CASE);
                        }
                        return null;
                    default:
                        String str11 = navDeepLink.n;
                        if (str11 != null) {
                            return new gk1(str11);
                        }
                        return null;
                }
            }
        });
        final byte b5 = 4;
        this.k = nr2.f(dr0Var, new Function0(this) { // from class: m31
            public final /* synthetic */ NavDeepLink b;

            {
                this.b = this;
            }

            /* JADX WARN: Code duplicated, block: B:62:0x019d  */
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                boolean z;
                List list;
                byte b6 = b5;
                NavDeepLink navDeepLink = this.b;
                switch (b6) {
                    case 0:
                        String str4 = navDeepLink.e;
                        if (str4 != null) {
                            return new gk1(str4, hk1.IGNORE_CASE);
                        }
                        return null;
                    case 1:
                        String str5 = navDeepLink.a;
                        if (str5 != null) {
                            gk1 gk1Var = NavDeepLink.v;
                            gk1Var.getClass();
                            z = gk1Var.a.matcher(str5).matches();
                        }
                        return Boolean.valueOf(z);
                    case 2:
                        gk1 gk1Var2 = NavDeepLink.q;
                        String str6 = navDeepLink.a;
                        LinkedHashMap linkedHashMap = new LinkedHashMap();
                        if (((Boolean) navDeepLink.g.getValue()).booleanValue()) {
                            l41 l41Var = l41.INSTANCE;
                            str6.getClass();
                            l41Var.getClass();
                            Uri uri = Uri.parse(str6);
                            uri.getClass();
                            for (String str7 : uri.getQueryParameterNames()) {
                                StringBuilder sb = new StringBuilder();
                                List<String> queryParameters = uri.getQueryParameters(str7);
                                if (queryParameters.size() > 1) {
                                    jj1.j("Query parameter ", str7, " must only be present once in ", str6, ". To support repeated query parameters, use an array type for your argument and the pattern provided in your URI will be used to parse each query parameter instance.");
                                    return null;
                                }
                                String str8 = (String) uo.H(queryParameters);
                                if (str8 == null) {
                                    navDeepLink.i = true;
                                    str8 = str7;
                                }
                                gk1 gk1Var3 = NavDeepLink.r;
                                gk1Var3.getClass();
                                str8.getClass();
                                Matcher matcher = gk1Var3.a.matcher(str8);
                                matcher.getClass();
                                o31 o31Var = new o31();
                                int i = 0;
                                for (ao aoVar = !matcher.find(0) ? null : new ao(matcher, str8); aoVar != null; aoVar = aoVar.o()) {
                                    yv0 yv0VarE = ((zv0) aoVar.d).e(1);
                                    yv0VarE.getClass();
                                    o31Var.b.add(yv0VarE.a);
                                    if (aoVar.n().a > i) {
                                        String strSubstring = str8.substring(i, aoVar.n().a);
                                        gk1.Companion.getClass();
                                        String strQuote = Pattern.quote(strSubstring);
                                        strQuote.getClass();
                                        sb.append(strQuote);
                                    }
                                    sb.append("([\\s\\S]+?)?");
                                    i = aoVar.n().b + 1;
                                }
                                if (i < str8.length()) {
                                    fk1 fk1Var = gk1.Companion;
                                    String strSubstring2 = str8.substring(i);
                                    fk1Var.getClass();
                                    String strQuote2 = Pattern.quote(strSubstring2);
                                    strQuote2.getClass();
                                    sb.append(strQuote2);
                                }
                                sb.append("$");
                                o31Var.a = NavDeepLink.f(sb.toString());
                                linkedHashMap.put(str7, o31Var);
                            }
                        }
                        return linkedHashMap;
                    case 3:
                        gk1 gk1Var4 = NavDeepLink.q;
                        String str9 = navDeepLink.a;
                        if (str9 == null) {
                            return null;
                        }
                        l41.INSTANCE.getClass();
                        Uri uri2 = Uri.parse(str9);
                        uri2.getClass();
                        if (uri2.getFragment() == null) {
                            return null;
                        }
                        ArrayList arrayList2 = new ArrayList();
                        Uri uri3 = Uri.parse(str9);
                        uri3.getClass();
                        String fragment = uri3.getFragment();
                        StringBuilder sb2 = new StringBuilder();
                        fragment.getClass();
                        NavDeepLink.a(fragment, arrayList2, sb2);
                        return new z91(arrayList2, sb2.toString());
                    case 4:
                        gk1 gk1Var5 = NavDeepLink.q;
                        z91 z91Var = (z91) navDeepLink.j.getValue();
                        return (z91Var == null || (list = (List) z91Var.a) == null) ? new ArrayList() : list;
                    case 5:
                        gk1 gk1Var6 = NavDeepLink.q;
                        z91 z91Var2 = (z91) navDeepLink.j.getValue();
                        if (z91Var2 != null) {
                            return (String) z91Var2.b;
                        }
                        return null;
                    case 6:
                        String str10 = (String) navDeepLink.l.getValue();
                        if (str10 != null) {
                            return new gk1(str10, hk1.IGNORE_CASE);
                        }
                        return null;
                    default:
                        String str11 = navDeepLink.n;
                        if (str11 != null) {
                            return new gk1(str11);
                        }
                        return null;
                }
            }
        });
        final byte b6 = 5;
        this.l = nr2.f(dr0Var, new Function0(this) { // from class: m31
            public final /* synthetic */ NavDeepLink b;

            {
                this.b = this;
            }

            /* JADX WARN: Code duplicated, block: B:62:0x019d  */
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                boolean z;
                List list;
                byte b7 = b6;
                NavDeepLink navDeepLink = this.b;
                switch (b7) {
                    case 0:
                        String str4 = navDeepLink.e;
                        if (str4 != null) {
                            return new gk1(str4, hk1.IGNORE_CASE);
                        }
                        return null;
                    case 1:
                        String str5 = navDeepLink.a;
                        if (str5 != null) {
                            gk1 gk1Var = NavDeepLink.v;
                            gk1Var.getClass();
                            z = gk1Var.a.matcher(str5).matches();
                        }
                        return Boolean.valueOf(z);
                    case 2:
                        gk1 gk1Var2 = NavDeepLink.q;
                        String str6 = navDeepLink.a;
                        LinkedHashMap linkedHashMap = new LinkedHashMap();
                        if (((Boolean) navDeepLink.g.getValue()).booleanValue()) {
                            l41 l41Var = l41.INSTANCE;
                            str6.getClass();
                            l41Var.getClass();
                            Uri uri = Uri.parse(str6);
                            uri.getClass();
                            for (String str7 : uri.getQueryParameterNames()) {
                                StringBuilder sb = new StringBuilder();
                                List<String> queryParameters = uri.getQueryParameters(str7);
                                if (queryParameters.size() > 1) {
                                    jj1.j("Query parameter ", str7, " must only be present once in ", str6, ". To support repeated query parameters, use an array type for your argument and the pattern provided in your URI will be used to parse each query parameter instance.");
                                    return null;
                                }
                                String str8 = (String) uo.H(queryParameters);
                                if (str8 == null) {
                                    navDeepLink.i = true;
                                    str8 = str7;
                                }
                                gk1 gk1Var3 = NavDeepLink.r;
                                gk1Var3.getClass();
                                str8.getClass();
                                Matcher matcher = gk1Var3.a.matcher(str8);
                                matcher.getClass();
                                o31 o31Var = new o31();
                                int i = 0;
                                for (ao aoVar = !matcher.find(0) ? null : new ao(matcher, str8); aoVar != null; aoVar = aoVar.o()) {
                                    yv0 yv0VarE = ((zv0) aoVar.d).e(1);
                                    yv0VarE.getClass();
                                    o31Var.b.add(yv0VarE.a);
                                    if (aoVar.n().a > i) {
                                        String strSubstring = str8.substring(i, aoVar.n().a);
                                        gk1.Companion.getClass();
                                        String strQuote = Pattern.quote(strSubstring);
                                        strQuote.getClass();
                                        sb.append(strQuote);
                                    }
                                    sb.append("([\\s\\S]+?)?");
                                    i = aoVar.n().b + 1;
                                }
                                if (i < str8.length()) {
                                    fk1 fk1Var = gk1.Companion;
                                    String strSubstring2 = str8.substring(i);
                                    fk1Var.getClass();
                                    String strQuote2 = Pattern.quote(strSubstring2);
                                    strQuote2.getClass();
                                    sb.append(strQuote2);
                                }
                                sb.append("$");
                                o31Var.a = NavDeepLink.f(sb.toString());
                                linkedHashMap.put(str7, o31Var);
                            }
                        }
                        return linkedHashMap;
                    case 3:
                        gk1 gk1Var4 = NavDeepLink.q;
                        String str9 = navDeepLink.a;
                        if (str9 == null) {
                            return null;
                        }
                        l41.INSTANCE.getClass();
                        Uri uri2 = Uri.parse(str9);
                        uri2.getClass();
                        if (uri2.getFragment() == null) {
                            return null;
                        }
                        ArrayList arrayList2 = new ArrayList();
                        Uri uri3 = Uri.parse(str9);
                        uri3.getClass();
                        String fragment = uri3.getFragment();
                        StringBuilder sb2 = new StringBuilder();
                        fragment.getClass();
                        NavDeepLink.a(fragment, arrayList2, sb2);
                        return new z91(arrayList2, sb2.toString());
                    case 4:
                        gk1 gk1Var5 = NavDeepLink.q;
                        z91 z91Var = (z91) navDeepLink.j.getValue();
                        return (z91Var == null || (list = (List) z91Var.a) == null) ? new ArrayList() : list;
                    case 5:
                        gk1 gk1Var6 = NavDeepLink.q;
                        z91 z91Var2 = (z91) navDeepLink.j.getValue();
                        if (z91Var2 != null) {
                            return (String) z91Var2.b;
                        }
                        return null;
                    case 6:
                        String str10 = (String) navDeepLink.l.getValue();
                        if (str10 != null) {
                            return new gk1(str10, hk1.IGNORE_CASE);
                        }
                        return null;
                    default:
                        String str11 = navDeepLink.n;
                        if (str11 != null) {
                            return new gk1(str11);
                        }
                        return null;
                }
            }
        });
        final byte b7 = 6;
        this.m = new j02(new Function0(this) { // from class: m31
            public final /* synthetic */ NavDeepLink b;

            {
                this.b = this;
            }

            /* JADX WARN: Code duplicated, block: B:62:0x019d  */
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                boolean z;
                List list;
                byte b8 = b7;
                NavDeepLink navDeepLink = this.b;
                switch (b8) {
                    case 0:
                        String str4 = navDeepLink.e;
                        if (str4 != null) {
                            return new gk1(str4, hk1.IGNORE_CASE);
                        }
                        return null;
                    case 1:
                        String str5 = navDeepLink.a;
                        if (str5 != null) {
                            gk1 gk1Var = NavDeepLink.v;
                            gk1Var.getClass();
                            z = gk1Var.a.matcher(str5).matches();
                        }
                        return Boolean.valueOf(z);
                    case 2:
                        gk1 gk1Var2 = NavDeepLink.q;
                        String str6 = navDeepLink.a;
                        LinkedHashMap linkedHashMap = new LinkedHashMap();
                        if (((Boolean) navDeepLink.g.getValue()).booleanValue()) {
                            l41 l41Var = l41.INSTANCE;
                            str6.getClass();
                            l41Var.getClass();
                            Uri uri = Uri.parse(str6);
                            uri.getClass();
                            for (String str7 : uri.getQueryParameterNames()) {
                                StringBuilder sb = new StringBuilder();
                                List<String> queryParameters = uri.getQueryParameters(str7);
                                if (queryParameters.size() > 1) {
                                    jj1.j("Query parameter ", str7, " must only be present once in ", str6, ". To support repeated query parameters, use an array type for your argument and the pattern provided in your URI will be used to parse each query parameter instance.");
                                    return null;
                                }
                                String str8 = (String) uo.H(queryParameters);
                                if (str8 == null) {
                                    navDeepLink.i = true;
                                    str8 = str7;
                                }
                                gk1 gk1Var3 = NavDeepLink.r;
                                gk1Var3.getClass();
                                str8.getClass();
                                Matcher matcher = gk1Var3.a.matcher(str8);
                                matcher.getClass();
                                o31 o31Var = new o31();
                                int i = 0;
                                for (ao aoVar = !matcher.find(0) ? null : new ao(matcher, str8); aoVar != null; aoVar = aoVar.o()) {
                                    yv0 yv0VarE = ((zv0) aoVar.d).e(1);
                                    yv0VarE.getClass();
                                    o31Var.b.add(yv0VarE.a);
                                    if (aoVar.n().a > i) {
                                        String strSubstring = str8.substring(i, aoVar.n().a);
                                        gk1.Companion.getClass();
                                        String strQuote = Pattern.quote(strSubstring);
                                        strQuote.getClass();
                                        sb.append(strQuote);
                                    }
                                    sb.append("([\\s\\S]+?)?");
                                    i = aoVar.n().b + 1;
                                }
                                if (i < str8.length()) {
                                    fk1 fk1Var = gk1.Companion;
                                    String strSubstring2 = str8.substring(i);
                                    fk1Var.getClass();
                                    String strQuote2 = Pattern.quote(strSubstring2);
                                    strQuote2.getClass();
                                    sb.append(strQuote2);
                                }
                                sb.append("$");
                                o31Var.a = NavDeepLink.f(sb.toString());
                                linkedHashMap.put(str7, o31Var);
                            }
                        }
                        return linkedHashMap;
                    case 3:
                        gk1 gk1Var4 = NavDeepLink.q;
                        String str9 = navDeepLink.a;
                        if (str9 == null) {
                            return null;
                        }
                        l41.INSTANCE.getClass();
                        Uri uri2 = Uri.parse(str9);
                        uri2.getClass();
                        if (uri2.getFragment() == null) {
                            return null;
                        }
                        ArrayList arrayList2 = new ArrayList();
                        Uri uri3 = Uri.parse(str9);
                        uri3.getClass();
                        String fragment = uri3.getFragment();
                        StringBuilder sb2 = new StringBuilder();
                        fragment.getClass();
                        NavDeepLink.a(fragment, arrayList2, sb2);
                        return new z91(arrayList2, sb2.toString());
                    case 4:
                        gk1 gk1Var5 = NavDeepLink.q;
                        z91 z91Var = (z91) navDeepLink.j.getValue();
                        return (z91Var == null || (list = (List) z91Var.a) == null) ? new ArrayList() : list;
                    case 5:
                        gk1 gk1Var6 = NavDeepLink.q;
                        z91 z91Var2 = (z91) navDeepLink.j.getValue();
                        if (z91Var2 != null) {
                            return (String) z91Var2.b;
                        }
                        return null;
                    case 6:
                        String str10 = (String) navDeepLink.l.getValue();
                        if (str10 != null) {
                            return new gk1(str10, hk1.IGNORE_CASE);
                        }
                        return null;
                    default:
                        String str11 = navDeepLink.n;
                        if (str11 != null) {
                            return new gk1(str11);
                        }
                        return null;
                }
            }
        });
        final byte b8 = 7;
        this.o = new j02(new Function0(this) { // from class: m31
            public final /* synthetic */ NavDeepLink b;

            {
                this.b = this;
            }

            /* JADX WARN: Code duplicated, block: B:62:0x019d  */
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                boolean z;
                List list;
                byte b9 = b8;
                NavDeepLink navDeepLink = this.b;
                switch (b9) {
                    case 0:
                        String str4 = navDeepLink.e;
                        if (str4 != null) {
                            return new gk1(str4, hk1.IGNORE_CASE);
                        }
                        return null;
                    case 1:
                        String str5 = navDeepLink.a;
                        if (str5 != null) {
                            gk1 gk1Var = NavDeepLink.v;
                            gk1Var.getClass();
                            z = gk1Var.a.matcher(str5).matches();
                        }
                        return Boolean.valueOf(z);
                    case 2:
                        gk1 gk1Var2 = NavDeepLink.q;
                        String str6 = navDeepLink.a;
                        LinkedHashMap linkedHashMap = new LinkedHashMap();
                        if (((Boolean) navDeepLink.g.getValue()).booleanValue()) {
                            l41 l41Var = l41.INSTANCE;
                            str6.getClass();
                            l41Var.getClass();
                            Uri uri = Uri.parse(str6);
                            uri.getClass();
                            for (String str7 : uri.getQueryParameterNames()) {
                                StringBuilder sb = new StringBuilder();
                                List<String> queryParameters = uri.getQueryParameters(str7);
                                if (queryParameters.size() > 1) {
                                    jj1.j("Query parameter ", str7, " must only be present once in ", str6, ". To support repeated query parameters, use an array type for your argument and the pattern provided in your URI will be used to parse each query parameter instance.");
                                    return null;
                                }
                                String str8 = (String) uo.H(queryParameters);
                                if (str8 == null) {
                                    navDeepLink.i = true;
                                    str8 = str7;
                                }
                                gk1 gk1Var3 = NavDeepLink.r;
                                gk1Var3.getClass();
                                str8.getClass();
                                Matcher matcher = gk1Var3.a.matcher(str8);
                                matcher.getClass();
                                o31 o31Var = new o31();
                                int i = 0;
                                for (ao aoVar = !matcher.find(0) ? null : new ao(matcher, str8); aoVar != null; aoVar = aoVar.o()) {
                                    yv0 yv0VarE = ((zv0) aoVar.d).e(1);
                                    yv0VarE.getClass();
                                    o31Var.b.add(yv0VarE.a);
                                    if (aoVar.n().a > i) {
                                        String strSubstring = str8.substring(i, aoVar.n().a);
                                        gk1.Companion.getClass();
                                        String strQuote = Pattern.quote(strSubstring);
                                        strQuote.getClass();
                                        sb.append(strQuote);
                                    }
                                    sb.append("([\\s\\S]+?)?");
                                    i = aoVar.n().b + 1;
                                }
                                if (i < str8.length()) {
                                    fk1 fk1Var = gk1.Companion;
                                    String strSubstring2 = str8.substring(i);
                                    fk1Var.getClass();
                                    String strQuote2 = Pattern.quote(strSubstring2);
                                    strQuote2.getClass();
                                    sb.append(strQuote2);
                                }
                                sb.append("$");
                                o31Var.a = NavDeepLink.f(sb.toString());
                                linkedHashMap.put(str7, o31Var);
                            }
                        }
                        return linkedHashMap;
                    case 3:
                        gk1 gk1Var4 = NavDeepLink.q;
                        String str9 = navDeepLink.a;
                        if (str9 == null) {
                            return null;
                        }
                        l41.INSTANCE.getClass();
                        Uri uri2 = Uri.parse(str9);
                        uri2.getClass();
                        if (uri2.getFragment() == null) {
                            return null;
                        }
                        ArrayList arrayList2 = new ArrayList();
                        Uri uri3 = Uri.parse(str9);
                        uri3.getClass();
                        String fragment = uri3.getFragment();
                        StringBuilder sb2 = new StringBuilder();
                        fragment.getClass();
                        NavDeepLink.a(fragment, arrayList2, sb2);
                        return new z91(arrayList2, sb2.toString());
                    case 4:
                        gk1 gk1Var5 = NavDeepLink.q;
                        z91 z91Var = (z91) navDeepLink.j.getValue();
                        return (z91Var == null || (list = (List) z91Var.a) == null) ? new ArrayList() : list;
                    case 5:
                        gk1 gk1Var6 = NavDeepLink.q;
                        z91 z91Var2 = (z91) navDeepLink.j.getValue();
                        if (z91Var2 != null) {
                            return (String) z91Var2.b;
                        }
                        return null;
                    case 6:
                        String str10 = (String) navDeepLink.l.getValue();
                        if (str10 != null) {
                            return new gk1(str10, hk1.IGNORE_CASE);
                        }
                        return null;
                    default:
                        String str11 = navDeepLink.n;
                        if (str11 != null) {
                            return new gk1(str11);
                        }
                        return null;
                }
            }
        });
        if (str != null) {
            StringBuilder sb = new StringBuilder("^");
            if (!q.a.matcher(str).find()) {
                String strPattern = s.a.pattern();
                strPattern.getClass();
                sb.append(strPattern);
            }
            Pattern patternCompile = Pattern.compile("(\\?|#|$)");
            patternCompile.getClass();
            Matcher matcher = patternCompile.matcher(str);
            matcher.getClass();
            ao aoVar = !matcher.find(0) ? null : new ao(matcher, str);
            if (aoVar != null) {
                a(str.substring(0, aoVar.n().a), arrayList, sb);
                this.p = (t.a.matcher(sb).find() || u.a.matcher(sb).find()) ? false : true;
                sb.append("($|(\\?(.)*)|(#(.)*))");
            }
            this.e = f(sb.toString());
        }
        if (str3 == null) {
            return;
        }
        Pattern patternCompile2 = Pattern.compile("^[\\s\\S]+/[\\s\\S]+$");
        patternCompile2.getClass();
        if (!patternCompile2.matcher(str3).matches()) {
            p5.i(b2.q("The given mimeType ", str3, " does not match to required \"type/subtype\" format"));
            throw null;
        }
        Pattern patternCompile3 = Pattern.compile("/");
        patternCompile3.getClass();
        Matcher matcher2 = patternCompile3.matcher(str3);
        if (matcher2.find()) {
            ArrayList arrayList2 = new ArrayList(10);
            int iEnd = 0;
            do {
                arrayList2.add(str3.subSequence(iEnd, matcher2.start()).toString());
                iEnd = matcher2.end();
            } while (matcher2.find());
            arrayList2.add(str3.subSequence(iEnd, str3.length()).toString());
            listH = arrayList2;
        } else {
            listH = vo.h(str3.toString());
        }
        if (listH.isEmpty()) {
            listM = y40.INSTANCE;
        } else {
            ListIterator listIterator = listH.listIterator(listH.size());
            while (listIterator.hasPrevious()) {
                if (((String) listIterator.previous()).length() != 0) {
                    int iNextIndex = listIterator.nextIndex() + 1;
                    if (iNextIndex < 0) {
                        p5.i(b2.k(iNextIndex, "Requested element count ", " is less than zero."));
                        throw null;
                    }
                    if (iNextIndex == 0) {
                        listM = y40.INSTANCE;
                    } else if (iNextIndex >= listH.size()) {
                        listM = uo.X(listH);
                    } else if (iNextIndex == 1) {
                        listM = vo.h(uo.G(listH));
                    } else {
                        ArrayList arrayList3 = new ArrayList(iNextIndex);
                        Iterator it = listH.iterator();
                        int i = 0;
                        while (it.hasNext()) {
                            arrayList3.add(it.next());
                            i++;
                            if (i == iNextIndex) {
                                break;
                            }
                        }
                        listM = vo.m(arrayList3);
                    }
                }
            }
            listM = y40.INSTANCE;
        }
        this.n = bz1.s("^(" + ((String) listM.get(0)) + "|[*]+)/(" + ((String) listM.get(1)) + "|[*]+)$", "*|[*]", "[\\s\\S]");
    }

    public static void a(String str, ArrayList arrayList, StringBuilder sb) {
        gk1 gk1Var = r;
        gk1Var.getClass();
        Matcher matcher = gk1Var.a.matcher(str);
        matcher.getClass();
        int i = 0;
        for (ao aoVar = !matcher.find(0) ? null : new ao(matcher, str); aoVar != null; aoVar = aoVar.o()) {
            yv0 yv0VarE = ((zv0) aoVar.d).e(1);
            yv0VarE.getClass();
            arrayList.add(yv0VarE.a);
            if (aoVar.n().a > i) {
                fk1 fk1Var = gk1.Companion;
                String strSubstring = str.substring(i, aoVar.n().a);
                fk1Var.getClass();
                String strQuote = Pattern.quote(strSubstring);
                strQuote.getClass();
                sb.append(strQuote);
            }
            String strPattern = u.a.pattern();
            strPattern.getClass();
            sb.append(strPattern);
            i = aoVar.n().b + 1;
        }
        if (i < str.length()) {
            fk1 fk1Var2 = gk1.Companion;
            String strSubstring2 = str.substring(i);
            fk1Var2.getClass();
            String strQuote2 = Pattern.quote(strSubstring2);
            strQuote2.getClass();
            sb.append(strQuote2);
        }
    }

    public static String f(String str) {
        if (ty1.v(0, 2, str, "\\Q", false) < 0 || ty1.v(0, 2, str, "\\E", false) < 0) {
            return ty1.v(0, 2, str, "\\.\\*", false) >= 0 ? bz1.s(str, "\\.\\*", ".*") : str;
        }
        return bz1.s(str, ".*", "\\E.*\\Q");
    }

    public final int b(Uri uri) {
        String str;
        if (uri == null || (str = this.a) == null) {
            return 0;
        }
        List<String> pathSegments = uri.getPathSegments();
        l41.INSTANCE.getClass();
        Uri uri2 = Uri.parse(str);
        uri2.getClass();
        List<String> pathSegments2 = uri2.getPathSegments();
        pathSegments.getClass();
        pathSegments2.getClass();
        LinkedHashSet linkedHashSet = new LinkedHashSet();
        for (Object obj : pathSegments) {
            if (pathSegments2.contains(obj)) {
                linkedHashSet.add(obj);
            }
        }
        return linkedHashSet.size();
    }

    public final ArrayList c() {
        Collection collectionValues = ((Map) this.h.getValue()).values();
        ArrayList arrayList = new ArrayList();
        Iterator it = collectionValues.iterator();
        while (it.hasNext()) {
            ap.A(((o31) it.next()).b, arrayList);
        }
        return uo.P((List) this.k.getValue(), uo.P(arrayList, this.d));
    }

    public final boolean d(ao aoVar, Bundle bundle, Map map) {
        ArrayList arrayList = this.d;
        ArrayList arrayList2 = new ArrayList(wo.z(arrayList, 10));
        int size = arrayList.size();
        int i = 0;
        int i2 = 0;
        while (i2 < size) {
            Object obj = arrayList.get(i2);
            i2++;
            int i3 = i + 1;
            String strDecode = null;
            if (i < 0) {
                vo.q();
                throw null;
            }
            String str = (String) obj;
            yv0 yv0VarE = ((zv0) aoVar.d).e(i3);
            if (yv0VarE != null) {
                String str2 = yv0VarE.a;
                l41.INSTANCE.getClass();
                strDecode = Uri.decode(str2);
                strDecode.getClass();
            }
            if (strDecode == null) {
                strDecode = "";
            }
            NavArgument navArgument = (NavArgument) map.get(str);
            if (navArgument != null) {
                try {
                    navArgument.getType().parseAndPut(bundle, str, strDecode);
                } catch (IllegalArgumentException unused) {
                    return false;
                }
            } else {
                str.getClass();
                bundle.putString(str, strDecode);
            }
            arrayList2.add(w82.INSTANCE);
            i = i3;
        }
        return true;
    }

    /* JADX WARN: Code duplicated, block: B:44:0x00df  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r14v1, types: [int] */
    /* JADX WARN: Type inference failed for: r14v21 */
    /* JADX WARN: Type inference failed for: r14v4 */
    /* JADX WARN: Type inference failed for: r23v0, types: [java.util.Map] */
    public final boolean e(Uri uri, Bundle bundle, Map map) {
        ao aoVar;
        Object objValueOf;
        boolean z;
        Object obj;
        String query;
        NavDeepLink navDeepLink = this;
        for (Map.Entry entry : ((Map) navDeepLink.h.getValue()).entrySet()) {
            String str = (String) entry.getKey();
            o31 o31Var = (o31) entry.getValue();
            List<String> queryParameters = uri.getQueryParameters(str);
            if (navDeepLink.i && (query = uri.getQuery()) != null && !query.equals(uri.toString())) {
                queryParameters = vo.h(query);
            }
            z40.INSTANCE.getClass();
            boolean z2 = false;
            Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            ArrayList arrayList = o31Var.b;
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj2 = arrayList.get(i);
                i++;
                String str2 = (String) obj2;
                NavArgument navArgument = (NavArgument) map.get(str2);
                NavType<Object> type = navArgument != null ? navArgument.getType() : null;
                if ((type instanceof wf) && !navArgument.isDefaultValuePresent()) {
                    wf wfVar = (wf) type;
                    switch (wfVar.b) {
                        case 0:
                            obj = new boolean[0];
                            break;
                        case 1:
                            obj = y40.INSTANCE;
                            break;
                        case 2:
                            obj = new float[0];
                            break;
                        case 3:
                            obj = y40.INSTANCE;
                            break;
                        case 4:
                            obj = new int[0];
                            break;
                        case 5:
                            obj = y40.INSTANCE;
                            break;
                        case 6:
                            obj = new long[0];
                            break;
                        case 7:
                            obj = y40.INSTANCE;
                            break;
                        case 8:
                            obj = new String[0];
                            break;
                        default:
                            obj = y40.INSTANCE;
                            break;
                    }
                    wfVar.a(bundleA, str2, obj);
                }
            }
            for (String str3 : queryParameters) {
                String str4 = o31Var.a;
                if (str4 != null) {
                    Pattern patternCompile = Pattern.compile(str4);
                    patternCompile.getClass();
                    str3.getClass();
                    Matcher matcher = patternCompile.matcher(str3);
                    matcher.getClass();
                    if (matcher.matches()) {
                        aoVar = new ao(matcher, str3);
                    } else {
                        aoVar = null;
                    }
                } else {
                    aoVar = null;
                }
                if (aoVar == null) {
                    return z2;
                }
                ArrayList arrayList2 = o31Var.b;
                ArrayList arrayList3 = new ArrayList(wo.z(arrayList2, 10));
                int size2 = arrayList2.size();
                boolean z3 = z2;
                int i2 = z3 ? 1 : 0;
                ?? r14 = z3;
                while (i2 < size2) {
                    Object obj3 = arrayList2.get(i2);
                    i2++;
                    int i3 = r14 + 1;
                    if (r14 < 0) {
                        vo.q();
                        throw null;
                    }
                    String str5 = (String) obj3;
                    yv0 yv0VarE = ((zv0) aoVar.d).e(i3);
                    String str6 = yv0VarE != null ? yv0VarE.a : null;
                    if (str6 == null) {
                        str6 = "";
                    }
                    NavArgument navArgument2 = (NavArgument) map.get(str5);
                    try {
                        str5.getClass();
                        if (bundleA.containsKey(str5)) {
                            if (bundleA.containsKey(str5)) {
                                if (navArgument2 != null) {
                                    NavType<Object> type2 = navArgument2.getType();
                                    type2.parseAndPut(bundleA, str5, str6, type2.get(bundleA, str5));
                                }
                                z = false;
                            } else {
                                z = true;
                            }
                            objValueOf = Boolean.valueOf(z);
                        } else {
                            if (navArgument2 != null) {
                                try {
                                    navArgument2.getType().parseAndPut(bundleA, str5, str6);
                                } catch (IllegalArgumentException unused) {
                                    objValueOf = w82.INSTANCE;
                                }
                            } else {
                                bundleA.putString(str5, str6);
                            }
                            objValueOf = w82.INSTANCE;
                        }
                    } catch (IllegalArgumentException unused2) {
                    }
                    arrayList3.add(objValueOf);
                    z2 = false;
                    r14 = i3;
                }
            }
            bundle.putAll(bundleA);
            navDeepLink = this;
        }
        return true;
    }

    public final boolean equals(Object obj) {
        if (obj != null && (obj instanceof NavDeepLink)) {
            NavDeepLink navDeepLink = (NavDeepLink) obj;
            if (im0.c(this.a, navDeepLink.a) && im0.c(this.b, navDeepLink.b) && im0.c(this.c, navDeepLink.c)) {
                return true;
            }
        }
        return false;
    }

    public final String getAction() {
        return this.b;
    }

    public final Bundle getMatchingArguments(Uri uri, Map<String, NavArgument> map) {
        ao aoVarA;
        ao aoVarA2;
        String strDecode;
        uri.getClass();
        map.getClass();
        gk1 gk1Var = (gk1) this.f.getValue();
        if (gk1Var != null && (aoVarA = gk1Var.a(uri.toString())) != null) {
            z40.INSTANCE.getClass();
            Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            if (d(aoVarA, bundleA, map) && (!((Boolean) this.g.getValue()).booleanValue() || e(uri, bundleA, map))) {
                String fragment = uri.getFragment();
                gk1 gk1Var2 = (gk1) this.m.getValue();
                if (gk1Var2 != null && (aoVarA2 = gk1Var2.a(String.valueOf(fragment))) != null) {
                    List list = (List) this.k.getValue();
                    ArrayList arrayList = new ArrayList(wo.z(list, 10));
                    int i = 0;
                    for (Object obj : list) {
                        int i2 = i + 1;
                        if (i < 0) {
                            vo.q();
                            throw null;
                        }
                        String str = (String) obj;
                        yv0 yv0VarE = ((zv0) aoVarA2.d).e(i2);
                        if (yv0VarE != null) {
                            String str2 = yv0VarE.a;
                            l41.INSTANCE.getClass();
                            strDecode = Uri.decode(str2);
                            strDecode.getClass();
                        } else {
                            strDecode = null;
                        }
                        if (strDecode == null) {
                            strDecode = "";
                        }
                        NavArgument navArgument = map.get(str);
                        if (navArgument != null) {
                            try {
                                navArgument.getType().parseAndPut(bundleA, str, strDecode);
                            } catch (IllegalArgumentException unused) {
                            }
                        } else {
                            str.getClass();
                            bundleA.putString(str, strDecode);
                        }
                        arrayList.add(w82.INSTANCE);
                        i = i2;
                    }
                }
                if (vo.j(map, new n31(bundleA, (byte) 0)).isEmpty()) {
                    return bundleA;
                }
            }
        }
        return null;
    }

    public final String getMimeType() {
        return this.c;
    }

    /* JADX WARN: Code duplicated, block: B:43:0x00fe  */
    /* JADX WARN: Code duplicated, block: B:44:0x0107  */
    /* JADX WARN: Code duplicated, block: B:50:0x013c  */
    /* JADX WARN: Code duplicated, block: B:53:0x014a  */
    /* JADX WARN: Code duplicated, block: B:58:0x015e A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:59:0x0160 A[EDGE_INSN: B:59:0x0160->B:73:0x01a0 BREAK  A[LOOP:1: B:51:0x0144->B:87:?]] */
    /* JADX WARN: Code duplicated, block: B:60:0x0163  */
    /* JADX WARN: Code duplicated, block: B:62:0x0169 A[EDGE_INSN: B:62:0x0169->B:73:0x01a0 BREAK  A[LOOP:1: B:51:0x0144->B:87:?]] */
    /* JADX WARN: Code duplicated, block: B:63:0x016e A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:64:0x0170 A[EDGE_INSN: B:64:0x0170->B:73:0x01a0 BREAK  A[LOOP:1: B:51:0x0144->B:87:?]] */
    /* JADX WARN: Code duplicated, block: B:65:0x0179  */
    /* JADX WARN: Code duplicated, block: B:68:0x0189  */
    /* JADX WARN: Code duplicated, block: B:71:0x0198  */
    /* JADX WARN: Code duplicated, block: B:72:0x019e A[EDGE_INSN: B:72:0x019e->B:73:0x01a0 BREAK  A[LOOP:1: B:51:0x0144->B:87:?]] */
    /* JADX WARN: Code duplicated, block: B:75:0x01b2  */
    /* JADX WARN: Code duplicated, block: B:78:0x01b9  */
    /* JADX WARN: Code duplicated, block: B:85:0x019e A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:86:0x0157 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:87:? A[LOOP:1: B:51:0x0144->B:87:?, LOOP_END, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:89:0x0193 A[EDGE_INSN: B:89:0x0193->B:70:0x0193 BREAK  A[LOOP:2: B:66:0x0183->B:90:?], SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:90:? A[LOOP:2: B:66:0x0183->B:90:?, LOOP_END, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:98:? A[RETURN, SYNTHETIC] */
    public final int getMimeTypeMatchRating(String str) {
        List listH;
        List listM;
        String strK;
        String str2;
        Matcher matcher;
        ArrayList arrayList;
        int iEnd;
        List listH2;
        List listM2;
        String str3;
        int i;
        ListIterator listIterator;
        int iNextIndex;
        ArrayList arrayList2;
        Iterator it;
        int i2;
        str.getClass();
        String str4 = this.c;
        if (str4 == null) {
            return -1;
        }
        gk1 gk1Var = (gk1) this.o.getValue();
        gk1Var.getClass();
        if (!gk1Var.a.matcher(str).matches()) {
            return -1;
        }
        Pattern patternCompile = Pattern.compile("/");
        patternCompile.getClass();
        Matcher matcher2 = patternCompile.matcher(str4);
        if (matcher2.find()) {
            ArrayList arrayList3 = new ArrayList(10);
            int iEnd2 = 0;
            do {
                arrayList3.add(str4.subSequence(iEnd2, matcher2.start()).toString());
                iEnd2 = matcher2.end();
            } while (matcher2.find());
            arrayList3.add(str4.subSequence(iEnd2, str4.length()).toString());
            listH = arrayList3;
        } else {
            listH = vo.h(str4.toString());
        }
        if (listH.isEmpty()) {
            listM = y40.INSTANCE;
            String str5 = (String) listM.get(0);
            str2 = (String) listM.get(1);
            Pattern patternCompile2 = Pattern.compile("/");
            patternCompile2.getClass();
            matcher = patternCompile2.matcher(str);
            if (matcher.find()) {
                arrayList = new ArrayList(10);
                iEnd = 0;
                do {
                    arrayList.add(str.subSequence(iEnd, matcher.start()).toString());
                    iEnd = matcher.end();
                } while (matcher.find());
                arrayList.add(str.subSequence(iEnd, str.length()).toString());
                listH2 = arrayList;
            } else {
                listH2 = vo.h(str.toString());
            }
            if (listH2.isEmpty()) {
                listIterator = listH2.listIterator(listH2.size());
                while (true) {
                    if (listIterator.hasPrevious()) {
                        listM2 = y40.INSTANCE;
                        break;
                    }
                    if (((String) listIterator.previous()).length() == 0) {
                        iNextIndex = listIterator.nextIndex() + 1;
                        if (iNextIndex >= 0) {
                            if (iNextIndex == 0) {
                                if (iNextIndex >= listH2.size()) {
                                    if (iNextIndex == 1) {
                                        arrayList2 = new ArrayList(iNextIndex);
                                        it = listH2.iterator();
                                        i2 = 0;
                                        while (it.hasNext()) {
                                            arrayList2.add(it.next());
                                            i2++;
                                            if (i2 == iNextIndex) {
                                                break;
                                                break;
                                            }
                                        }
                                        listM2 = vo.m(arrayList2);
                                        break;
                                    }
                                    listM2 = vo.h(uo.G(listH2));
                                    break;
                                }
                                listM2 = uo.X(listH2);
                                break;
                            }
                            listM2 = y40.INSTANCE;
                            break;
                        }
                        strK = b2.k(iNextIndex, "Requested element count ", " is less than zero.");
                    }
                }
            } else {
                listM2 = y40.INSTANCE;
                break;
            }
            String str6 = (String) listM2.get(0);
            str3 = (String) listM2.get(1);
            if (im0.c(str5, str6)) {
            }
            if (im0.c(str2, str3)) {
                return i + 1;
            }
            return i;
        }
        ListIterator listIterator2 = listH.listIterator(listH.size());
        while (true) {
            if (!listIterator2.hasPrevious()) {
                listM = y40.INSTANCE;
                break;
            }
            if (((String) listIterator2.previous()).length() != 0) {
                int iNextIndex2 = listIterator2.nextIndex() + 1;
                if (iNextIndex2 >= 0) {
                    if (iNextIndex2 != 0) {
                        if (iNextIndex2 < listH.size()) {
                            if (iNextIndex2 != 1) {
                                ArrayList arrayList4 = new ArrayList(iNextIndex2);
                                Iterator it2 = listH.iterator();
                                int i3 = 0;
                                while (it2.hasNext()) {
                                    arrayList4.add(it2.next());
                                    i3++;
                                    if (i3 == iNextIndex2) {
                                        break;
                                    }
                                }
                                listM = vo.m(arrayList4);
                                break;
                            }
                            listM = vo.h(uo.G(listH));
                            break;
                        }
                        listM = uo.X(listH);
                        break;
                    }
                    listM = y40.INSTANCE;
                    break;
                }
                strK = b2.k(iNextIndex2, "Requested element count ", " is less than zero.");
            }
        }
        String str7 = (String) listM.get(0);
        str2 = (String) listM.get(1);
        Pattern patternCompile3 = Pattern.compile("/");
        patternCompile3.getClass();
        matcher = patternCompile3.matcher(str);
        if (matcher.find()) {
            listH2 = vo.h(str.toString());
        } else {
            arrayList = new ArrayList(10);
            iEnd = 0;
            do {
                arrayList.add(str.subSequence(iEnd, matcher.start()).toString());
                iEnd = matcher.end();
            } while (matcher.find());
            arrayList.add(str.subSequence(iEnd, str.length()).toString());
            listH2 = arrayList;
        }
        if (listH2.isEmpty()) {
            listM2 = y40.INSTANCE;
            break;
        }
        listIterator = listH2.listIterator(listH2.size());
        while (true) {
            if (listIterator.hasPrevious()) {
                listM2 = y40.INSTANCE;
                break;
            }
            if (((String) listIterator.previous()).length() == 0) {
                iNextIndex = listIterator.nextIndex() + 1;
                if (iNextIndex >= 0) {
                    if (iNextIndex == 0) {
                        if (iNextIndex >= listH2.size()) {
                            if (iNextIndex == 1) {
                                arrayList2 = new ArrayList(iNextIndex);
                                it = listH2.iterator();
                                i2 = 0;
                                while (it.hasNext()) {
                                    arrayList2.add(it.next());
                                    i2++;
                                    if (i2 == iNextIndex) {
                                        break;
                                    }
                                }
                                listM2 = vo.m(arrayList2);
                                break;
                            }
                            listM2 = vo.h(uo.G(listH2));
                            break;
                        }
                        listM2 = uo.X(listH2);
                        break;
                    }
                    listM2 = y40.INSTANCE;
                    break;
                }
                strK = b2.k(iNextIndex, "Requested element count ", " is less than zero.");
            }
        }
        String str8 = (String) listM2.get(0);
        str3 = (String) listM2.get(1);
        i = im0.c(str7, str8) ? 2 : 0;
        if (im0.c(str2, str3)) {
            return i + 1;
        }
        return i;
        p5.i(strK);
        return 0;
    }

    public final String getUriPattern() {
        return this.a;
    }

    public final int hashCode() {
        String str = this.a;
        int iHashCode = (str != null ? str.hashCode() : 0) * 31;
        String str2 = this.b;
        int iHashCode2 = (iHashCode + (str2 != null ? str2.hashCode() : 0)) * 31;
        String str3 = this.c;
        return iHashCode2 + (str3 != null ? str3.hashCode() : 0);
    }

    public final boolean isExactDeepLink() {
        return this.p;
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public NavDeepLink(String str) {
        this(str, null, null);
        str.getClass();
    }
}
