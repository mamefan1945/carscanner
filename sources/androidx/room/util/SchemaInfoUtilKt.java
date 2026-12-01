package androidx.room.util;

import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.ap;
import defpackage.b50;
import defpackage.bz1;
import defpackage.cb;
import defpackage.ec0;
import defpackage.gw;
import defpackage.im0;
import defpackage.ps0;
import defpackage.ty1;
import defpackage.u6;
import defpackage.uo;
import defpackage.vo;
import defpackage.wo;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SchemaInfoUtilKt {
    public static final String[] a = {"tokenize=", "compress=", "content=", "languageid=", "matchinfo=", "notindexed=", "order=", "prefix=", "uncompress="};

    /* JADX WARN: Code duplicated, block: B:52:0x00c4  */
    /* JADX WARN: Code duplicated, block: B:54:0x00ca  */
    /* JADX WARN: Code duplicated, block: B:55:0x00d2  */
    public static final Set a(String str) {
        Character ch;
        Character ch2;
        str.getClass();
        if (str.length() == 0) {
            return b50.INSTANCE;
        }
        String strSubstring = str.substring(ty1.w(str, '(', 0, 6) + 1, ty1.y(str, ')'));
        ArrayList arrayList = new ArrayList();
        cb cbVar = new cb();
        int i = -1;
        int i2 = 0;
        int i3 = 0;
        while (i2 < strSubstring.length()) {
            char cCharAt = strSubstring.charAt(i2);
            int i4 = i3 + 1;
            if (cCharAt == '\"' || cCharAt == '\'') {
                if (cbVar.isEmpty()) {
                    cbVar.addFirst(Character.valueOf(cCharAt));
                } else {
                    ch = (Character) cbVar.h();
                    if (ch != null && ch.charValue() == cCharAt) {
                        ap.C(cbVar);
                    }
                }
            } else if (cCharAt != ',') {
                if (cCharAt != '[') {
                    if (cCharAt != ']') {
                        if (cCharAt == '`') {
                            if (cbVar.isEmpty()) {
                                cbVar.addFirst(Character.valueOf(cCharAt));
                            } else {
                                ch = (Character) cbVar.h();
                                if (ch != null) {
                                    ap.C(cbVar);
                                }
                            }
                        }
                    } else if (!cbVar.isEmpty() && (ch2 = (Character) cbVar.h()) != null && ch2.charValue() == '[') {
                        ap.C(cbVar);
                    }
                } else if (cbVar.isEmpty()) {
                    cbVar.addFirst(Character.valueOf(cCharAt));
                }
            } else if (cbVar.isEmpty()) {
                String strSubstring2 = strSubstring.substring(i + 1, i3);
                int length = strSubstring2.length() - 1;
                int i5 = 0;
                boolean z = false;
                while (i5 <= length) {
                    boolean z2 = im0.h(strSubstring2.charAt(!z ? i5 : length), 32) <= 0;
                    if (z) {
                        if (!z2) {
                            break;
                        }
                        length--;
                    } else if (z2) {
                        i5++;
                    } else {
                        z = true;
                    }
                }
                arrayList.add(strSubstring2.subSequence(i5, length + 1).toString());
                i = i3;
            }
            i2++;
            i3 = i4;
        }
        arrayList.add(ty1.F(strSubstring.substring(i + 1)).toString());
        ArrayList arrayList2 = new ArrayList();
        int size = arrayList.size();
        int i6 = 0;
        while (i6 < size) {
            Object obj = arrayList.get(i6);
            i6++;
            String str2 = (String) obj;
            for (int i7 = 0; i7 < 9; i7++) {
                if (bz1.t(str2, a[i7])) {
                    arrayList2.add(obj);
                    break;
                }
            }
        }
        return uo.a0(arrayList2);
    }

    public static final List b(SQLiteStatement sQLiteStatement) {
        int iColumnIndexOf = SQLiteStatementUtil.columnIndexOf(sQLiteStatement, "id");
        int iColumnIndexOf2 = SQLiteStatementUtil.columnIndexOf(sQLiteStatement, "seq");
        int iColumnIndexOf3 = SQLiteStatementUtil.columnIndexOf(sQLiteStatement, TypedValues.TransitionType.S_FROM);
        int iColumnIndexOf4 = SQLiteStatementUtil.columnIndexOf(sQLiteStatement, TypedValues.TransitionType.S_TO);
        ps0 ps0VarF = vo.f();
        while (sQLiteStatement.step()) {
            ps0VarF.add(new ec0((int) sQLiteStatement.getLong(iColumnIndexOf), sQLiteStatement.getText(iColumnIndexOf3), sQLiteStatement.getText(iColumnIndexOf4), (int) sQLiteStatement.getLong(iColumnIndexOf2)));
        }
        return uo.S(vo.b(ps0VarF));
    }

    public static final TableInfo.Index c(SQLiteConnection sQLiteConnection, String str, boolean z) throws Exception {
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("PRAGMA index_xinfo(`" + str + "`)");
        try {
            int iColumnIndexOf = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare, "seqno");
            int iColumnIndexOf2 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare, "cid");
            int iColumnIndexOf3 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare, AppMeasurementSdk.ConditionalUserProperty.NAME);
            int iColumnIndexOf4 = SQLiteStatementUtil.columnIndexOf(sQLiteStatementPrepare, "desc");
            if (iColumnIndexOf != -1 && iColumnIndexOf2 != -1 && iColumnIndexOf3 != -1 && iColumnIndexOf4 != -1) {
                LinkedHashMap linkedHashMap = new LinkedHashMap();
                LinkedHashMap linkedHashMap2 = new LinkedHashMap();
                while (sQLiteStatementPrepare.step()) {
                    if (((int) sQLiteStatementPrepare.getLong(iColumnIndexOf2)) >= 0) {
                        int i = (int) sQLiteStatementPrepare.getLong(iColumnIndexOf);
                        String text = sQLiteStatementPrepare.getText(iColumnIndexOf3);
                        String str2 = sQLiteStatementPrepare.getLong(iColumnIndexOf4) > 0 ? "DESC" : "ASC";
                        linkedHashMap.put(Integer.valueOf(i), text);
                        linkedHashMap2.put(Integer.valueOf(i), str2);
                    }
                }
                List listT = uo.T(new u6((byte) 6), linkedHashMap.entrySet());
                ArrayList arrayList = new ArrayList(wo.z(listT, 10));
                Iterator it = listT.iterator();
                while (it.hasNext()) {
                    arrayList.add((String) ((Map.Entry) it.next()).getValue());
                }
                List listX = uo.X(arrayList);
                List listT2 = uo.T(new u6((byte) 7), linkedHashMap2.entrySet());
                ArrayList arrayList2 = new ArrayList(wo.z(listT2, 10));
                Iterator it2 = listT2.iterator();
                while (it2.hasNext()) {
                    arrayList2.add((String) ((Map.Entry) it2.next()).getValue());
                }
                TableInfo.Index index = new TableInfo.Index(str, z, listX, uo.X(arrayList2));
                gw.b(sQLiteStatementPrepare, null);
                return index;
            }
            gw.b(sQLiteStatementPrepare, null);
            return null;
        } catch (Throwable th) {
            try {
                throw th;
            } catch (Throwable th2) {
                gw.b(sQLiteStatementPrepare, th);
                throw th2;
            }
        }
    }
}
