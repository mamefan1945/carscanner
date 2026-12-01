package defpackage;

import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import java.io.PrintWriter;
import java.io.StringWriter;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import java.util.ListIterator;
import java.util.RandomAccess;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class er implements SQLiteConnection, k21 {
    public final SQLiteConnection a;
    public final k21 b;
    public CoroutineContext c;
    public Throwable d;
    public final dr e;

    public er(SQLiteConnection sQLiteConnection, int i) {
        m21 m21Var = new m21();
        sQLiteConnection.getClass();
        this.a = sQLiteConnection;
        this.b = m21Var;
        this.e = i > 0 ? new dr(this, i) : null;
    }

    @Override // defpackage.k21
    public final Object a(ss ssVar) {
        return this.b.a(ssVar);
    }

    @Override // defpackage.k21
    public final void c(Object obj) {
        this.b.c(null);
    }

    @Override // java.lang.AutoCloseable
    public final void close() throws Exception {
        dr drVar = this.e;
        if (drVar != null) {
            drVar.e(-1);
        }
        this.a.close();
    }

    public final void i(StringBuilder sb) {
        Iterable iterableH;
        int i;
        if (this.c == null && this.d == null) {
            sb.append("\t\tStatus: Free connection");
            sb.append('\n');
        } else {
            sb.append("\t\tStatus: Acquired connection");
            sb.append('\n');
            CoroutineContext coroutineContext = this.c;
            if (coroutineContext != null) {
                sb.append("\t\tCoroutine: " + coroutineContext);
                sb.append('\n');
            }
            Throwable th = this.d;
            if (th != null) {
                sb.append("\t\tAcquired:");
                sb.append('\n');
                StringWriter stringWriter = new StringWriter();
                PrintWriter printWriter = new PrintWriter(stringWriter);
                th.printStackTrace(printWriter);
                printWriter.flush();
                String string = stringWriter.toString();
                string.getClass();
                List listZ = ty1.z(string);
                listZ.getClass();
                int size = listZ.size() - 1;
                if (size <= 0) {
                    iterableH = y40.INSTANCE;
                } else if (size == 1) {
                    iterableH = vo.h(uo.M(listZ));
                } else {
                    ArrayList arrayList = new ArrayList(size);
                    if (listZ instanceof RandomAccess) {
                        int size2 = listZ.size();
                        for (int i2 = 1; i2 < size2; i2++) {
                            arrayList.add(listZ.get(i2));
                        }
                    } else {
                        ListIterator listIterator = listZ.listIterator(1);
                        while (listIterator.hasNext()) {
                            arrayList.add(listIterator.next());
                        }
                    }
                    iterableH = arrayList;
                }
                Iterator it = iterableH.iterator();
                while (it.hasNext()) {
                    sb.append("\t\t" + ((String) it.next()));
                    sb.append('\n');
                }
            }
        }
        if (this.e != null) {
            StringBuilder sb2 = new StringBuilder("\t\tPrepared Statement Cache Size: ");
            dr drVar = this.e;
            synchronized (drVar.c) {
                i = drVar.d;
            }
            sb2.append(i);
            sb.append(sb2.toString());
            sb.append('\n');
        }
    }

    @Override // androidx.sqlite.SQLiteConnection
    public final boolean inTransaction() {
        return this.a.inTransaction();
    }

    @Override // androidx.sqlite.SQLiteConnection
    public final SQLiteStatement prepare(String str) {
        str.getClass();
        dr drVar = this.e;
        if (drVar == null) {
            return this.a.prepare(str);
        }
        Object objC = drVar.c(str);
        objC.getClass();
        return new cr((SQLiteStatement) objC);
    }

    public final String toString() {
        return this.a.toString();
    }
}
